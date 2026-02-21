using System;
using System.Collections;
using System.Collections.Generic;
using MiniJSON;
using UnityEngine;

/// <summary>
/// Manages PvP Matchmaking, Room state, and Battle synchronization via Firebase RTDB.
/// ── Data Structure in Firebase ──
/// /lobby/{roomId}:  { host, hostDeck, status, createdAt }
/// /rooms/{roomId}:  { players, state, currentTurn, actions[], winner }
/// /leaderboard/{playerId}: { wins, losses, rating }
/// </summary>
public class FirebasePvPManager : MonoBehaviour
{
	// ──────────────────────────────────────────────
	// Singleton
	// ──────────────────────────────────────────────
	private static FirebasePvPManager instance;

	public static FirebasePvPManager Instance
	{
		get
		{
			if (instance == null)
			{
				GameObject go = new GameObject("FirebasePvPManager");
				instance = go.AddComponent<FirebasePvPManager>();
				DontDestroyOnLoad(go);
			}
			return instance;
		}
	}

	// ──────────────────────────────────────────────
	// State
	// ──────────────────────────────────────────────
	public string CurrentRoomId { get; private set; }
	public string LocalPlayerId { get; private set; }
	public bool IsHost { get; private set; }
	public bool IsInRoom { get; private set; }
	public bool IsBattleActive { get; private set; }

	// Callbacks
	public Action OnOpponentJoined;
	public Action<Dictionary<string, object>> OnBattleStateUpdated;
	public Action<Dictionary<string, object>> OnOpponentAction;
	public Action<string> OnBattleEnded;
	public Action<string> OnError;

	private Coroutine pollCoroutine;
	private int lastActionIndex = 0;

	// ──────────────────────────────────────────────
	// Player Identity
	// ──────────────────────────────────────────────

	public void SetPlayerId(string playerId)
	{
		LocalPlayerId = playerId;
		TFUtils.DebugLog("[PvP] Player ID set: " + playerId);
	}

	// ──────────────────────────────────────────────
	// Lobby: Create Room
	// ──────────────────────────────────────────────

	/// <summary>
	/// Host creates a room and waits for an opponent.
	/// </summary>
	public void CreateRoom(string hostDeckJson, string hostLeader, int hostLevel)
	{
		string roomId = GenerateRoomId();
		CurrentRoomId = roomId;
		IsHost = true;
		IsInRoom = true;
		lastActionIndex = 0;

		// Lobby entry
		Dictionary<string, object> lobbyEntry = new Dictionary<string, object>();
		lobbyEntry["host"] = LocalPlayerId;
		lobbyEntry["hostLeader"] = hostLeader;
		lobbyEntry["hostLevel"] = hostLevel;
		lobbyEntry["status"] = "waiting";
		lobbyEntry["createdAt"] = GetTimestamp();

		FirebaseRESTHelper.Instance.Put("lobby/" + roomId, lobbyEntry);

		// Room data
		Dictionary<string, object> roomData = new Dictionary<string, object>();

		Dictionary<string, object> players = new Dictionary<string, object>();
		Dictionary<string, object> hostPlayer = new Dictionary<string, object>();
		hostPlayer["id"] = LocalPlayerId;
		hostPlayer["deck"] = hostDeckJson;
		hostPlayer["leader"] = hostLeader;
		hostPlayer["level"] = hostLevel;
		hostPlayer["hp"] = 25;
		hostPlayer["energy"] = 0;
		players["host"] = hostPlayer;
		roomData["players"] = players;

		Dictionary<string, object> state = new Dictionary<string, object>();
		state["turn"] = 0;
		state["currentPlayer"] = "host";
		state["phase"] = "waiting_for_opponent";
		state["winner"] = "";
		roomData["state"] = state;

		FirebaseRESTHelper.Instance.Put("rooms/" + roomId, roomData, delegate(Dictionary<string, object> result)
		{
			TFUtils.DebugLog("[PvP] Room created: " + roomId);
			// Start polling for opponent to join
			pollCoroutine = StartCoroutine(PollForOpponent());
		});
	}

	// ──────────────────────────────────────────────
	// Lobby: List Rooms
	// ──────────────────────────────────────────────

	/// <summary>
	/// Get all available rooms from the lobby.
	/// </summary>
	public void ListRooms(Action<Dictionary<string, object>> onRoomsLoaded)
	{
		FirebaseRESTHelper.Instance.Get("lobby", delegate(Dictionary<string, object> rooms)
		{
			if (rooms == null)
			{
				rooms = new Dictionary<string, object>();
			}
			// Filter only "waiting" rooms
			Dictionary<string, object> available = new Dictionary<string, object>();
			foreach (KeyValuePair<string, object> kvp in rooms)
			{
				if (kvp.Key == "_value") continue;
				Dictionary<string, object> room = kvp.Value as Dictionary<string, object>;
				if (room != null && room.ContainsKey("status") && (string)room["status"] == "waiting")
				{
					available[kvp.Key] = room;
				}
			}
			if (onRoomsLoaded != null) onRoomsLoaded(available);
		});
	}

	// ──────────────────────────────────────────────
	// Lobby: Join Room
	// ──────────────────────────────────────────────

	/// <summary>
	/// Guest joins an existing room.
	/// </summary>
	public void JoinRoom(string roomId, string guestDeckJson, string guestLeader, int guestLevel)
	{
		CurrentRoomId = roomId;
		IsHost = false;
		IsInRoom = true;
		lastActionIndex = 0;

		// Update lobby status
		Dictionary<string, object> lobbyUpdate = new Dictionary<string, object>();
		lobbyUpdate["status"] = "full";
		lobbyUpdate["guest"] = LocalPlayerId;
		FirebaseRESTHelper.Instance.Patch("lobby/" + roomId, lobbyUpdate);

		// Add guest player to room
		Dictionary<string, object> guestPlayer = new Dictionary<string, object>();
		guestPlayer["id"] = LocalPlayerId;
		guestPlayer["deck"] = guestDeckJson;
		guestPlayer["leader"] = guestLeader;
		guestPlayer["level"] = guestLevel;
		guestPlayer["hp"] = 25;
		guestPlayer["energy"] = 0;

		FirebaseRESTHelper.Instance.Put("rooms/" + roomId + "/players/guest", guestPlayer, delegate(Dictionary<string, object> result)
		{
			TFUtils.DebugLog("[PvP] Joined room: " + roomId);

			// Update state to playing
			Dictionary<string, object> stateUpdate = new Dictionary<string, object>();
			stateUpdate["phase"] = "playing";
			FirebaseRESTHelper.Instance.Patch("rooms/" + roomId + "/state", stateUpdate);

			// Start polling for battle updates
			IsBattleActive = true;
			pollCoroutine = StartCoroutine(PollBattleState());
		});
	}

	// ──────────────────────────────────────────────
	// Battle: Send Action
	// ──────────────────────────────────────────────

	/// <summary>
	/// Send a game action (play card, attack, end turn, etc.)
	/// </summary>
	public void SendAction(string actionType, Dictionary<string, object> actionData)
	{
		if (!IsBattleActive || string.IsNullOrEmpty(CurrentRoomId))
		{
			TFUtils.DebugLog("[PvP] Cannot send action - no active battle");
			return;
		}

		Dictionary<string, object> action = new Dictionary<string, object>();
		action["player"] = IsHost ? "host" : "guest";
		action["playerId"] = LocalPlayerId;
		action["type"] = actionType;
		action["data"] = actionData;
		action["timestamp"] = GetTimestamp();

		FirebaseRESTHelper.Instance.Push("rooms/" + CurrentRoomId + "/actions", action, delegate(string key)
		{
			TFUtils.DebugLog("[PvP] Action sent: " + actionType + " key=" + key);
		});
	}

	/// <summary>
	/// Update player HP/Energy state.
	/// </summary>
	public void UpdatePlayerState(int hp, int energy)
	{
		if (!IsBattleActive || string.IsNullOrEmpty(CurrentRoomId)) return;

		string playerPath = IsHost ? "host" : "guest";
		Dictionary<string, object> update = new Dictionary<string, object>();
		update["hp"] = hp;
		update["energy"] = energy;

		FirebaseRESTHelper.Instance.Patch("rooms/" + CurrentRoomId + "/players/" + playerPath, update);
	}

	/// <summary>
	/// Advance the turn counter and switch the active player.
	/// </summary>
	public void EndTurn(int nextTurnNumber)
	{
		if (!IsBattleActive || string.IsNullOrEmpty(CurrentRoomId)) return;

		Dictionary<string, object> stateUpdate = new Dictionary<string, object>();
		stateUpdate["turn"] = nextTurnNumber;
		stateUpdate["currentPlayer"] = IsHost ? "guest" : "host";

		FirebaseRESTHelper.Instance.Patch("rooms/" + CurrentRoomId + "/state", stateUpdate);

		SendAction("end_turn", new Dictionary<string, object>());
	}

	/// <summary>
	/// Declare the winner and end the battle.
	/// </summary>
	public void DeclareWinner(string winnerId)
	{
		if (string.IsNullOrEmpty(CurrentRoomId)) return;

		Dictionary<string, object> stateUpdate = new Dictionary<string, object>();
		stateUpdate["phase"] = "finished";
		stateUpdate["winner"] = winnerId;

		FirebaseRESTHelper.Instance.Patch("rooms/" + CurrentRoomId + "/state", stateUpdate, delegate(Dictionary<string, object> result)
		{
			TFUtils.DebugLog("[PvP] Winner declared: " + winnerId);
			IsBattleActive = false;

			// Clean up lobby
			FirebaseRESTHelper.Instance.Delete("lobby/" + CurrentRoomId);

			// Update leaderboard
			UpdateLeaderboard(winnerId);
		});
	}

	// ──────────────────────────────────────────────
	// Leaderboard
	// ──────────────────────────────────────────────

	public void GetLeaderboard(Action<Dictionary<string, object>> callback)
	{
		FirebaseRESTHelper.Instance.Get("leaderboard", callback);
	}

	private void UpdateLeaderboard(string winnerId)
	{
		// Update winner
		FirebaseRESTHelper.Instance.Get("leaderboard/" + winnerId, delegate(Dictionary<string, object> data)
		{
			int wins = 0;
			if (data != null && data.ContainsKey("wins"))
			{
				wins = Convert.ToInt32(data["wins"]);
			}
			Dictionary<string, object> update = new Dictionary<string, object>();
			update["wins"] = wins + 1;
			update["playerId"] = winnerId;
			update["lastPlayed"] = GetTimestamp();
			FirebaseRESTHelper.Instance.Patch("leaderboard/" + winnerId, update);
		});
	}

	// ──────────────────────────────────────────────
	// Polling
	// ──────────────────────────────────────────────

	private IEnumerator PollForOpponent()
	{
		TFUtils.DebugLog("[PvP] Polling for opponent...");
		while (IsInRoom && !IsBattleActive)
		{
			FirebaseRESTHelper.Instance.Get("rooms/" + CurrentRoomId + "/players/guest", delegate(Dictionary<string, object> guest)
			{
				if (guest != null && guest.ContainsKey("id"))
				{
					TFUtils.DebugLog("[PvP] Opponent joined!");
					IsBattleActive = true;

					// Update room state
					Dictionary<string, object> stateUpdate = new Dictionary<string, object>();
					stateUpdate["phase"] = "playing";
					FirebaseRESTHelper.Instance.Patch("rooms/" + CurrentRoomId + "/state", stateUpdate);

					if (OnOpponentJoined != null) OnOpponentJoined();

					// Switch to battle polling
					if (pollCoroutine != null) StopCoroutine(pollCoroutine);
					pollCoroutine = StartCoroutine(PollBattleState());
				}
			});
			yield return new WaitForSeconds(2f);
		}
	}

	private IEnumerator PollBattleState()
	{
		TFUtils.DebugLog("[PvP] Battle polling started");
		while (IsBattleActive)
		{
			// Poll state
			FirebaseRESTHelper.Instance.Get("rooms/" + CurrentRoomId + "/state", delegate(Dictionary<string, object> state)
			{
				if (state == null) return;

				if (OnBattleStateUpdated != null) OnBattleStateUpdated(state);

				// Check if battle ended
				if (state.ContainsKey("phase") && (string)state["phase"] == "finished")
				{
					IsBattleActive = false;
					string winner = state.ContainsKey("winner") ? (string)state["winner"] : "";
					if (OnBattleEnded != null) OnBattleEnded(winner);
				}
			});

			// Poll actions
			FirebaseRESTHelper.Instance.Get("rooms/" + CurrentRoomId + "/actions", delegate(Dictionary<string, object> actions)
			{
				if (actions == null) return;

				int index = 0;
				foreach (KeyValuePair<string, object> kvp in actions)
				{
					if (kvp.Key == "_value") continue;
					index++;
					if (index <= lastActionIndex) continue;

					lastActionIndex = index;
					Dictionary<string, object> action = kvp.Value as Dictionary<string, object>;
					if (action == null) continue;

					// Only process opponent actions
					string actionPlayer = action.ContainsKey("player") ? (string)action["player"] : "";
					string myRole = IsHost ? "host" : "guest";
					if (actionPlayer != myRole)
					{
						if (OnOpponentAction != null) OnOpponentAction(action);
					}
				}
			});

			yield return new WaitForSeconds(1f);
		}
	}

	// ──────────────────────────────────────────────
	// Cleanup
	// ──────────────────────────────────────────────

	public void LeaveRoom()
	{
		if (pollCoroutine != null)
		{
			StopCoroutine(pollCoroutine);
			pollCoroutine = null;
		}

		if (!string.IsNullOrEmpty(CurrentRoomId))
		{
			if (IsBattleActive)
			{
				// If leaving mid-battle, opponent wins
				string opponentId = IsHost ? "guest" : "host";
				DeclareWinner(opponentId);
			}
			else
			{
				// Just clean up the room
				FirebaseRESTHelper.Instance.Delete("rooms/" + CurrentRoomId);
				FirebaseRESTHelper.Instance.Delete("lobby/" + CurrentRoomId);
			}
		}

		CurrentRoomId = null;
		IsHost = false;
		IsInRoom = false;
		IsBattleActive = false;
		lastActionIndex = 0;
	}

	// ──────────────────────────────────────────────
	// Utility
	// ──────────────────────────────────────────────

	private string GenerateRoomId()
	{
		return "room_" + DateTime.UtcNow.Ticks.ToString("x") + "_" + UnityEngine.Random.Range(1000, 9999);
	}

	private long GetTimestamp()
	{
		return (long)(DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
	}

	private void OnDestroy()
	{
		if (pollCoroutine != null)
		{
			StopCoroutine(pollCoroutine);
		}
	}
}
