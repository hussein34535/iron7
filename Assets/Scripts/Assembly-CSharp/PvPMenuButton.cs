using UnityEngine;

/// <summary>
/// Attach this component to a button in the Main Menu scene.
/// When clicked, it loads the PvP Lobby scene.
/// 
/// Usage in Unity Editor:
///   1. Create a button GameObject under your MainMenu UI.
///   2. Attach this script to it.
///   3. Add a UIButtonMessage component pointing to this object,
///      with "OnClick" as the function name.
/// </summary>
public class PvPMenuButton : MonoBehaviour
{
	public void OnClick()
	{
		TFUtils.DebugLog("[PvP] PvP button clicked, loading lobby...");
		UnityEngine.SceneManagement.SceneManager.LoadScene("PvP_Lobby");
	}
}
