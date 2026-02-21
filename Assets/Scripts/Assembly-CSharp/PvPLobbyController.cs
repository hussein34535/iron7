using System;
using System.Collections;
using System.Collections.Generic;
using MiniJSON;
using UnityEngine;

/// <summary>
/// UI controller for the PvP Lobby.
/// Allows host to create a room and guest to browse and join rooms.
/// Designed to be attached to a NGUI-based lobby panel.
/// </summary>
public class PvPLobbyController : MonoBehaviour
{
	// ──────────────────────────────────────────────
	// UI References (assign in Inspector)
	// ──────────────────────────────────────────────
	public UILabel StatusLabel;
	public UILabel RoomListLabel;
	public UILabel RoomCodeLabel;
	public GameObject CreateRoomButton;
	public GameObject RefreshButton;
	public GameObject BackButton;
	public GameObject RoomEntryPrefab;
	public UIGrid RoomGrid;

	// ──────────────────────────────────────────────
	// State
	// ──────────────────────────────────────────────
	private bool isWaiting = false;
	private string currentRoomCode = "";

	private void Start()
	{
		// Initialize the player ID from save data
		PlayerInfoScript playerInfo = PlayerInfoScript.GetInstance();
		if (playerInfo != null)
		{
			string playerId = SessionManager.GetInstance().PlayerID;
			FirebasePvPManager.Instance.SetPlayerId(playerId);
		}

		// Listen for opponent joining
		FirebasePvPManager.Instance.OnOpponentJoined += OnOpponentJoined;
		FirebasePvPManager.Instance.OnError += OnError;

		SetStatus(KFFLocalization.Get("!!PVP_LOBBY_WELCOME"));
		RefreshRoomList();
	}

	private void OnDestroy()
	{
		FirebasePvPManager.Instance.OnOpponentJoined -= OnOpponentJoined;
		FirebasePvPManager.Instance.OnError -= OnError;
	}

	// ──────────────────────────────────────────────
	// UI Actions
	// ──────────────────────────────────────────────

	/// <summary>
	/// Called when the "Create Room" button is pressed.
	/// </summary>
	public void OnCreateRoomPressed()
	{
		if (isWaiting) return;
		isWaiting = true;

		SetStatus(KFFLocalization.Get("!!PVP_CREATING_ROOM"));

		// Get current deck data
		PlayerInfoScript instance = PlayerInfoScript.GetInstance();
		PlayerDeckManager deckManager = instance.DeckManager;
		Deck currentDeck = deckManager.Decks[instance.SelectedMPDeck];

		Dictionary<string, object> deckDict = new Dictionary<string, object>();
		List<string> cardIds = new List<string>();
		foreach (CardItem card in currentDeck.GetCards())
		{
			if (card != null && card.Form != null) cardIds.Add(card.Form.ID);
		}
		deckDict["cards"] = cardIds;
		
		List<string> landscapes = new List<string>();
		for (int i = 0; i < currentDeck.GetLandscapeCount(); i++)
		{
			landscapes.Add(currentDeck.GetLandscape(i).ToString());
		}
		deckDict["landscapes"] = landscapes;
		
		string deckJson = MiniJSON.Json.Serialize(deckDict);
		string leader = instance.MPDeckLeaderID;
		int level = 1; // Temporary fix since Level doesn't exist

		FirebasePvPManager.Instance.CreateRoom(deckJson, leader, level);

		currentRoomCode = FirebasePvPManager.Instance.CurrentRoomId;
		if (RoomCodeLabel != null)
		{
			RoomCodeLabel.text = currentRoomCode;
		}
		SetStatus(KFFLocalization.Get("!!PVP_WAITING_OPPONENT") + "\n" + currentRoomCode);

		// Hide create button, show waiting UI
		if (CreateRoomButton != null) CreateRoomButton.SetActive(false);
	}

	/// <summary>
	/// Called when the "Refresh" button is pressed.
	/// </summary>
	public void OnRefreshPressed()
	{
		RefreshRoomList();
	}

	/// <summary>
	/// Called when the "Back" button is pressed.
	/// </summary>
	public void OnBackPressed()
	{
		if (FirebasePvPManager.Instance.IsInRoom)
		{
			FirebasePvPManager.Instance.LeaveRoom();
		}
		// Return to main menu
		UnityEngine.SceneManagement.SceneManager.LoadScene("FrontEnd_NEW");
	}

	/// <summary>
	/// Called when a room entry is tapped.
	/// </summary>
	public void OnRoomSelected(string roomId)
	{
		if (isWaiting) return;
		isWaiting = true;

		SetStatus(KFFLocalization.Get("!!PVP_JOINING_ROOM"));

		PlayerInfoScript instance = PlayerInfoScript.GetInstance();
		PlayerDeckManager deckManager = instance.DeckManager;
		Deck currentDeck = deckManager.Decks[instance.SelectedMPDeck];

		Dictionary<string, object> deckDict = new Dictionary<string, object>();
		List<string> cardIds = new List<string>();
		foreach (CardItem card in currentDeck.GetCards())
		{
			if (card != null && card.Form != null) cardIds.Add(card.Form.ID);
		}
		deckDict["cards"] = cardIds;
		
		List<string> landscapes = new List<string>();
		for (int i = 0; i < currentDeck.GetLandscapeCount(); i++)
		{
			landscapes.Add(currentDeck.GetLandscape(i).ToString());
		}
		deckDict["landscapes"] = landscapes;
		
		string deckJson = MiniJSON.Json.Serialize(deckDict);
		string leader = instance.MPDeckLeaderID;
		int level = 1; // Temporary fix since Level doesn't exist

		FirebasePvPManager.Instance.JoinRoom(roomId, deckJson, leader, level);

		// Transition to battle
		StartCoroutine(TransitionToBattle());
	}

	// ──────────────────────────────────────────────
	// Room List
	// ──────────────────────────────────────────────

	private void RefreshRoomList()
	{
		SetStatus(KFFLocalization.Get("!!PVP_LOADING_ROOMS"));

		FirebasePvPManager.Instance.ListRooms(delegate(Dictionary<string, object> rooms)
		{
			if (rooms == null || rooms.Count == 0)
			{
				SetStatus(KFFLocalization.Get("!!PVP_NO_ROOMS"));
				if (RoomListLabel != null)
				{
					RoomListLabel.text = KFFLocalization.Get("!!PVP_NO_ROOMS");
				}
				return;
			}

			SetStatus(rooms.Count + " " + KFFLocalization.Get("!!PVP_ROOMS_FOUND"));

			// Build room list text
			string listText = "";
			foreach (KeyValuePair<string, object> kvp in rooms)
			{
				Dictionary<string, object> room = kvp.Value as Dictionary<string, object>;
				if (room == null) continue;

				string host = room.ContainsKey("host") ? (string)room["host"] : "Unknown";
				string leader = room.ContainsKey("hostLeader") ? (string)room["hostLeader"] : "?";
				int level = room.ContainsKey("hostLevel") ? Convert.ToInt32(room["hostLevel"]) : 0;

				listText += "[" + kvp.Key + "] " + host + " | Lv." + level + " | " + leader + "\n";
			}

			if (RoomListLabel != null)
			{
				RoomListLabel.text = listText;
			}
		});
	}

	// ──────────────────────────────────────────────
	// Callbacks
	// ──────────────────────────────────────────────

	private void OnOpponentJoined()
	{
		SetStatus(KFFLocalization.Get("!!PVP_OPPONENT_FOUND"));
		StartCoroutine(TransitionToBattle());
	}

	private void OnError(string error)
	{
		SetStatus("Error: " + error);
		isWaiting = false;
		if (CreateRoomButton != null) CreateRoomButton.SetActive(true);
	}

	private IEnumerator TransitionToBattle()
	{
		SetStatus(KFFLocalization.Get("!!PVP_STARTING_BATTLE"));
		yield return new WaitForSeconds(1.5f);

		// Flag the battle as PvP
		PvPBattleController.Instance.StartPvPBattle();

		// Load the battle scene
		UnityEngine.SceneManagement.SceneManager.LoadScene("Battle_PVP");
	}

	// ──────────────────────────────────────────────
	// Helpers
	// ──────────────────────────────────────────────

	private void SetStatus(string text)
	{
		TFUtils.DebugLog("[PvPLobby] " + text);
		if (StatusLabel != null)
		{
			StatusLabel.text = text;
		}
	}
}
