using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Bridges the existing CardWars battle system with Firebase PvP.
/// Hooks into FirebasePvPManager callbacks and translates them
/// into game actions (play card, attack creature, end turn, etc.).
/// </summary>
public class PvPBattleController : MonoBehaviour
{
	private static PvPBattleController instance;

	public static PvPBattleController Instance
	{
		get
		{
			if (instance == null)
			{
				GameObject go = new GameObject("PvPBattleController");
				instance = go.AddComponent<PvPBattleController>();
				DontDestroyOnLoad(go);
			}
			return instance;
		}
	}

	/// <summary>True when the current battle is a PvP match (not AI).</summary>
	public bool IsPvPBattle { get; private set; }

	/// <summary>True when it is this player's turn.</summary>
	public bool IsMyTurn { get; private set; }

	public int CurrentTurn { get; private set; }

	// ── Actions the opponent performed, queued for playback ──
	private Queue<Dictionary<string, object>> opponentActionQueue = new Queue<Dictionary<string, object>>();

	// ──────────────────────────────────────────────
	// Lifecycle
	// ──────────────────────────────────────────────

	/// <summary>
	/// Call this BEFORE loading the battle scene to flag it as PvP.
	/// </summary>
	public void StartPvPBattle()
	{
		IsPvPBattle = true;
		IsMyTurn = FirebasePvPManager.Instance.IsHost; // Host goes first
		CurrentTurn = 0;

		// Subscribe to Firebase events
		FirebasePvPManager.Instance.OnBattleStateUpdated += OnStateUpdated;
		FirebasePvPManager.Instance.OnOpponentAction += OnOpponentAction;
		FirebasePvPManager.Instance.OnBattleEnded += OnBattleEnded;

		TFUtils.DebugLog("[PvPBattle] PvP battle started. IsHost=" + FirebasePvPManager.Instance.IsHost);
	}

	/// <summary>
	/// Call when the battle ends (win/loss/disconnect).
	/// </summary>
	public void EndPvPBattle()
	{
		IsPvPBattle = false;
		IsMyTurn = false;

		// Unsubscribe
		FirebasePvPManager.Instance.OnBattleStateUpdated -= OnStateUpdated;
		FirebasePvPManager.Instance.OnOpponentAction -= OnOpponentAction;
		FirebasePvPManager.Instance.OnBattleEnded -= OnBattleEnded;

		opponentActionQueue.Clear();
		TFUtils.DebugLog("[PvPBattle] PvP battle ended");
	}

	// ──────────────────────────────────────────────
	// Sending Actions
	// ──────────────────────────────────────────────

	/// <summary>
	/// Player plays a card from hand to a lane.
	/// </summary>
	public void SendPlayCard(string cardId, int laneIndex)
	{
		if (!IsPvPBattle || !IsMyTurn) return;

		Dictionary<string, object> data = new Dictionary<string, object>();
		data["cardId"] = cardId;
		data["lane"] = laneIndex;

		FirebasePvPManager.Instance.SendAction("play_card", data);
	}

	/// <summary>
	/// Player attacks with a creature in a lane.
	/// </summary>
	public void SendAttack(int laneIndex)
	{
		if (!IsPvPBattle || !IsMyTurn) return;

		Dictionary<string, object> data = new Dictionary<string, object>();
		data["lane"] = laneIndex;

		FirebasePvPManager.Instance.SendAction("attack", data);
	}

	/// <summary>
	/// Player casts a spell card.
	/// </summary>
	public void SendCastSpell(string cardId, int targetLane)
	{
		if (!IsPvPBattle || !IsMyTurn) return;

		Dictionary<string, object> data = new Dictionary<string, object>();
		data["cardId"] = cardId;
		data["targetLane"] = targetLane;

		FirebasePvPManager.Instance.SendAction("cast_spell", data);
	}

	/// <summary>
	/// Player ends their turn.
	/// </summary>
	public void SendEndTurn()
	{
		if (!IsPvPBattle || !IsMyTurn) return;

		CurrentTurn++;
		IsMyTurn = false;
		FirebasePvPManager.Instance.EndTurn(CurrentTurn);
		TFUtils.DebugLog("[PvPBattle] Turn ended. Now waiting for opponent.");
	}

	/// <summary>
	/// Report updated HP (call after taking damage, healing, etc.).
	/// </summary>
	public void SyncHP(int hp, int energy)
	{
		if (!IsPvPBattle) return;
		FirebasePvPManager.Instance.UpdatePlayerState(hp, energy);
	}

	/// <summary>
	/// Declare victory (call when opponent HP reaches 0).
	/// </summary>
	public void ReportWin()
	{
		if (!IsPvPBattle) return;
		FirebasePvPManager.Instance.DeclareWinner(FirebasePvPManager.Instance.LocalPlayerId);
	}

	// ──────────────────────────────────────────────
	// Receiving Actions
	// ──────────────────────────────────────────────

	/// <summary>
	/// Check if there are queued opponent actions to process.
	/// Call this from the battle loop on each frame/step.
	/// </summary>
	public bool HasPendingOpponentAction()
	{
		return opponentActionQueue.Count > 0;
	}

	/// <summary>
	/// Dequeue and return the next opponent action.
	/// </summary>
	public Dictionary<string, object> GetNextOpponentAction()
	{
		if (opponentActionQueue.Count == 0) return null;
		return opponentActionQueue.Dequeue();
	}

	// ──────────────────────────────────────────────
	// Firebase Callbacks
	// ──────────────────────────────────────────────

	private void OnStateUpdated(Dictionary<string, object> state)
	{
		if (state == null) return;

		if (state.ContainsKey("currentPlayer"))
		{
			string currentPlayer = (string)state["currentPlayer"];
			string myRole = FirebasePvPManager.Instance.IsHost ? "host" : "guest";
			IsMyTurn = (currentPlayer == myRole);
		}

		if (state.ContainsKey("turn"))
		{
			CurrentTurn = Convert.ToInt32(state["turn"]);
		}
	}

	private void OnOpponentAction(Dictionary<string, object> action)
	{
		if (action == null) return;
		TFUtils.DebugLog("[PvPBattle] Opponent action received: " + (action.ContainsKey("type") ? (string)action["type"] : "unknown"));
		opponentActionQueue.Enqueue(action);
	}

	private void OnBattleEnded(string winnerId)
	{
		TFUtils.DebugLog("[PvPBattle] Battle ended! Winner: " + winnerId);
		bool didWin = (winnerId == FirebasePvPManager.Instance.LocalPlayerId);
		// TODO: Show win/loss screen based on didWin
		EndPvPBattle();
	}
}
