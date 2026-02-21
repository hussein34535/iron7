using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AuthScreenController : MonoBehaviour
{
	public ConfirmPopupController GeneralPopup;
	public UIButtonTween GeneralPopupShowTween;
	public UIButtonTween AgeGateShowTween;
	public UIButtonTween LoginOptionsTween;
	public string NextSceneName = "AssetLoader";
	public BusyIconController busyIconController;

	private bool isComplete;
	public static bool AuthStarted;
	private static bool staticInited;

	// --- Startup Screen State ---

	// UI References (created programmatically)
	private GameObject startupRoot;
	private GameObject languagePanel;
	private GameObject modePanel;
	private UILabel titleLabel;

	// ==============================
	// Unity Lifecycle
	// ==============================

	private void Awake()
	{
		if (!staticInited)
		{
			SocialManager.Instance.playerLoggedOut += OnSocialLogout;
			AddAuthEvents();
			staticInited = true;
		}
	}

	private void Start()
	{
		UnityEngine.Debug.Log("AuthScreenController.Start() called.");
		AuthStarted = true;

		// Disable all legacy UI elements to prevent overlap with the new UI
		// We destroy them to ensure no Tweens or Animation scripts can re-enable them later.
		foreach (Transform child in transform)
		{
			Destroy(child.gameObject);
		}

		// Also explicitly destroy known tween targets in case they are outside this transform
		if (AgeGateShowTween != null && AgeGateShowTween.tweenTarget != null) 
		{
			Destroy(AgeGateShowTween.tweenTarget);
		}
		if (LoginOptionsTween != null && LoginOptionsTween.tweenTarget != null) 
		{
			Destroy(LoginOptionsTween.tweenTarget);
		}
		if (GeneralPopup != null) 
		{
			Destroy(GeneralPopup.gameObject);
		}

		if (busyIconController == null)
		{
			busyIconController = SLOTGame.GetInstance();
		}

		// Check if language was already selected (returning from scene reload)
		string savedMode = PlayerPrefs.GetString("GameMode", "");
		if (!string.IsNullOrEmpty(savedMode))
		{
			// Already chose, go straight to game
			UnityEngine.Debug.Log("AuthScreenController: GameMode already set to " + savedMode + ", starting game.");
			StartGameLoginFlow();
			return;
		}

		// Show the epic startup screen
		CreateStartupScreen();
	}

	private void Update()
	{
		if (!isComplete && PlayerInfoScript.GetInstance().IsReady())
		{
			isComplete = true;
		}
	}

	private void OnEnable()
	{
		HowOldAreYou.AgeGateDone += OnAgeGateDone;
		LoginOptions.LoginDone += OnLoginDone;
	}

	private void OnDisable()
	{
		HowOldAreYou.AgeGateDone -= OnAgeGateDone;
		LoginOptions.LoginDone -= OnLoginDone;
	}

	// ==============================
	// Startup Screen Builder
	// ==============================

	private void CreateStartupScreen()
	{
		UnityEngine.Debug.Log("AuthScreenController: Creating startup screen.");

		// Find the NGUI root camera
		UIRoot uiRoot = NGUITools.FindInParents<UIRoot>(gameObject);
		if (uiRoot == null) uiRoot = UnityEngine.Object.FindObjectOfType<UIRoot>();

		Transform parentTransform = (uiRoot != null) ? uiRoot.transform : transform;

		// Create root panel
		startupRoot = new GameObject("StartupScreen");
		startupRoot.transform.SetParent(parentTransform, false);
		startupRoot.transform.localPosition = Vector3.zero;
		startupRoot.transform.localScale = Vector3.one;

		UIPanel rootPanel = startupRoot.AddComponent<UIPanel>();

		// ---- Background ----
		CreateBackground(startupRoot.transform);

		// ---- Title ----
		titleLabel = CreateLabel(startupRoot.transform, "TitleLabel",
			"CARD WARS", 60, UIFont.Alignment.Center,
			new Color(1f, 0.85f, 0.2f, 1f), // Gold
			new Vector3(0, 250, 0));
		titleLabel.effectStyle = UILabel.Effect.Outline;
		titleLabel.effectColor = new Color(0.6f, 0.3f, 0f, 1f);
		titleLabel.effectDistance = new Vector2(3, 3);

		// ---- Subtitle ----
		CreateLabel(startupRoot.transform, "SubtitleLabel",
			"اختر لغتك | Choose Your Language", 28, UIFont.Alignment.Center,
			new Color(0.9f, 0.9f, 0.95f, 0.9f),
			new Vector3(0, 180, 0));

		// ---- Language Panel ----
		CreateLanguagePanel();

		// ---- Mode Panel (hidden initially) ----
		CreateModePanel();
		modePanel.SetActive(false);
	}

	private void CreateBackground(Transform parent)
	{
		// Create a dark semi-transparent background
		GameObject bgObj = new GameObject("Background");
		bgObj.transform.SetParent(parent, false);
		bgObj.transform.localPosition = Vector3.zero;
		bgObj.transform.localScale = Vector3.one;

		UITexture bgTex = bgObj.AddComponent<UITexture>();
		bgTex.transform.localScale = new Vector3(2000, 1500, 1);
		bgTex.color = new Color(0.05f, 0.02f, 0.1f, 0.95f); // Deep dark purple
		bgTex.depth = -10;

		// Decorative top bar
		GameObject topBar = new GameObject("TopBar");
		topBar.transform.SetParent(parent, false);
		topBar.transform.localPosition = new Vector3(0, 320, 0);

		UITexture topTex = topBar.AddComponent<UITexture>();
		topTex.transform.localScale = new Vector3(1200, 8, 1);
		topTex.color = new Color(1f, 0.75f, 0.1f, 0.8f); // Gold line
		topTex.depth = -5;

		// Decorative bottom bar
		GameObject botBar = new GameObject("BotBar");
		botBar.transform.SetParent(parent, false);
		botBar.transform.localPosition = new Vector3(0, -320, 0);

		UITexture botTex = botBar.AddComponent<UITexture>();
		botTex.transform.localScale = new Vector3(1200, 8, 1);
		botTex.color = new Color(1f, 0.75f, 0.1f, 0.8f);
		botTex.depth = -5;
	}

	private void CreateLanguagePanel()
	{
		languagePanel = new GameObject("LanguagePanel");
		languagePanel.transform.SetParent(startupRoot.transform, false);
		languagePanel.transform.localPosition = new Vector3(0, -20, 0);

		// Arabic Button
		CreateStyledButton(languagePanel.transform, "BtnArabic",
			"العربية", "Arabic",
			new Vector3(-200, 0, 0),
			new Color(0.15f, 0.55f, 0.85f, 1f),   // Blue
			new Color(0.1f, 0.35f, 0.65f, 1f),
			OnArabicSelected);

		// English Button
		CreateStyledButton(languagePanel.transform, "BtnEnglish",
			"English", "",
			new Vector3(200, 0, 0),
			new Color(0.2f, 0.7f, 0.3f, 1f),       // Green
			new Color(0.1f, 0.45f, 0.15f, 1f),
			OnEnglishSelected);

		// Sparkle decoration
		CreateLabel(languagePanel.transform, "SparkleLeft",
			"✦", 40, UIFont.Alignment.Center,
			new Color(1f, 0.85f, 0.3f, 0.7f),
			new Vector3(-420, 0, 0));

		CreateLabel(languagePanel.transform, "SparkleRight",
			"✦", 40, UIFont.Alignment.Center,
			new Color(1f, 0.85f, 0.3f, 0.7f),
			new Vector3(420, 0, 0));
	}

	private void CreateModePanel()
	{
		modePanel = new GameObject("ModePanel");
		modePanel.transform.SetParent(startupRoot.transform, false);
		modePanel.transform.localPosition = new Vector3(0, -20, 0);

		// Online Button — epic style
		CreateStyledButton(modePanel.transform, "BtnOnline",
			"⚔ Online ⚔", "أونلاين",
			new Vector3(-200, 0, 0),
			new Color(0.85f, 0.5f, 0.1f, 1f),      // Orange/Gold
			new Color(0.6f, 0.3f, 0.05f, 1f),
			OnOnlineSelected);

		// Offline Button — cozy style
		CreateStyledButton(modePanel.transform, "BtnOffline",
			"🛡 Offline 🛡", "أوفلاين",
			new Vector3(200, 0, 0),
			new Color(0.5f, 0.2f, 0.7f, 1f),        // Purple
			new Color(0.3f, 0.1f, 0.5f, 1f),
			OnOfflineSelected);

		// Bottom hint
		CreateLabel(modePanel.transform, "ModeHint",
			"Online = Play with servers | Offline = Play locally",
			18, UIFont.Alignment.Center,
			new Color(0.7f, 0.7f, 0.75f, 0.7f),
			new Vector3(0, -140, 0));
	}

	// ==============================
	// Button Factory
	// ==============================

	private void CreateStyledButton(Transform parent, string name,
		string mainText, string subText,
		Vector3 position, Color bgColor, Color borderColor,
		Action onClick)
	{
		// Button root
		GameObject btnRoot = new GameObject(name);
		btnRoot.transform.SetParent(parent, false);
		btnRoot.transform.localPosition = position;
		btnRoot.transform.localScale = Vector3.one;

		// Border (slightly larger background)
		GameObject border = new GameObject("Border");
		border.transform.SetParent(btnRoot.transform, false);
		border.transform.localPosition = Vector3.zero;

		UITexture borderTex = border.AddComponent<UITexture>();
		borderTex.transform.localScale = new Vector3(310, 190, 1);
		borderTex.color = borderColor;
		borderTex.depth = 0;

		// Main background
		GameObject bg = new GameObject("BG");
		bg.transform.SetParent(btnRoot.transform, false);
		bg.transform.localPosition = Vector3.zero;

		UITexture bgTex = bg.AddComponent<UITexture>();
		bgTex.transform.localScale = new Vector3(300, 180, 1);
		bgTex.color = bgColor;
		bgTex.depth = 1;

		// Inner glow/highlight
		GameObject highlight = new GameObject("Highlight");
		highlight.transform.SetParent(btnRoot.transform, false);
		highlight.transform.localPosition = new Vector3(0, 30, 0);

		UITexture hlTex = highlight.AddComponent<UITexture>();
		hlTex.transform.localScale = new Vector3(280, 60, 1);
		hlTex.color = new Color(1f, 1f, 1f, 0.15f);
		hlTex.depth = 2;

		// Main text
		UILabel mainLabel = CreateLabel(btnRoot.transform, "MainText",
			mainText, 36, UIFont.Alignment.Center,
			Color.white, new Vector3(0, subText.Length > 0 ? 15 : 0, 0));
		mainLabel.depth = 10;
		mainLabel.effectStyle = UILabel.Effect.Shadow;
		mainLabel.effectColor = new Color(0, 0, 0, 0.5f);
		mainLabel.effectDistance = new Vector2(2, -2);

		// Sub text (for bilingual display)
		if (!string.IsNullOrEmpty(subText))
		{
			UILabel subLabel = CreateLabel(btnRoot.transform, "SubText",
				subText, 20, UIFont.Alignment.Center,
				new Color(1f, 1f, 1f, 0.7f), new Vector3(0, -35, 0));
			subLabel.depth = 10;
		}

		// Box collider for clicks
		BoxCollider col = btnRoot.AddComponent<BoxCollider>();
		col.size = new Vector3(310, 190, 1);
		col.center = Vector3.zero;

		// Click handler via UIEventListener
		UIEventListener.Get(btnRoot).onClick = delegate(GameObject go) 
		{
			onClick();
		};
	}

	private UILabel CreateLabel(Transform parent, string name,
		string text, int fontSize, UIFont.Alignment alignment,
		Color color, Vector3 position)
	{
		GameObject labelObj = new GameObject(name);
		labelObj.transform.SetParent(parent, false);
		labelObj.transform.localPosition = position;
		labelObj.transform.localScale = Vector3.one;

		UILabel label = labelObj.AddComponent<UILabel>();
		label.text = text;
		label.color = color;
		label.depth = 5;

		// Use Arabic font if available
		UIFont arabicFont = Language.GetArabicFont();
		if (arabicFont != null)
		{
			label.font = arabicFont;
		}

		return label;
	}

	// ==============================
	// Selection Callbacks
	// ==============================

	private void OnArabicSelected()
	{
		UnityEngine.Debug.Log("AuthScreenController: Arabic selected.");
		Language.SwitchLanguage("AR");
		PlayerPrefs.SetString("SelectedLanguage", "AR");
		PlayerPrefs.Save();
		TransitionToModeSelection();
	}

	private void OnEnglishSelected()
	{
		UnityEngine.Debug.Log("AuthScreenController: English selected.");
		Language.SwitchLanguage("EN");
		PlayerPrefs.SetString("SelectedLanguage", "EN");
		PlayerPrefs.Save();
		TransitionToModeSelection();
	}

	private void TransitionToModeSelection()
	{
		// Update title and subtitle
		if (titleLabel != null)
		{
			titleLabel.text = "CARD WARS";
		}

		// Find and update subtitle
		Transform subtitleTf = startupRoot.transform.Find("SubtitleLabel");
		if (subtitleTf != null)
		{
			UILabel sub = subtitleTf.GetComponent<UILabel>();
			if (sub != null)
			{
				string lang = PlayerPrefs.GetString("SelectedLanguage", "EN");
				sub.text = (lang == "AR") ? "اختر نظام اللعب" : "Choose Your Game Mode";
			}
		}

		// Animate transition
		StartCoroutine(AnimatePhaseTransition());
	}

	private IEnumerator AnimatePhaseTransition()
	{
		// Fade out language panel
		float t = 0;
		while (t < 0.3f)
		{
			t += Time.deltaTime;
			float alpha = 1f - (t / 0.3f);
			SetPanelAlpha(languagePanel, alpha);
			yield return null;
		}

		languagePanel.SetActive(false);
		modePanel.SetActive(true);

		// Fade in mode panel
		SetPanelAlpha(modePanel, 0f);
		t = 0;
		while (t < 0.3f)
		{
			t += Time.deltaTime;
			float alpha = t / 0.3f;
			SetPanelAlpha(modePanel, alpha);
			yield return null;
		}
		SetPanelAlpha(modePanel, 1f);
	}

	private void SetPanelAlpha(GameObject panel, float alpha)
	{
		UIWidget[] widgets = panel.GetComponentsInChildren<UIWidget>(true);
		foreach (UIWidget w in widgets)
		{
			Color c = w.color;
			c.a = Mathf.Clamp01(alpha * (c.a > 0 ? 1f : 0f));
			w.color = c;
		}
	}

	private void OnOnlineSelected()
	{
		UnityEngine.Debug.Log("AuthScreenController: Online mode selected.");
		PlayerPrefs.SetString("GameMode", "online");
		PlayerPrefs.Save();
		StartCoroutine(FadeOutAndStart());
	}

	private void OnOfflineSelected()
	{
		UnityEngine.Debug.Log("AuthScreenController: Offline mode selected.");
		PlayerPrefs.SetString("GameMode", "offline");
		PlayerPrefs.Save();
		StartCoroutine(FadeOutAndStart());
	}

	private IEnumerator FadeOutAndStart()
	{
		// Fade out entire startup screen
		float t = 0;
		while (t < 0.5f)
		{
			t += Time.deltaTime;
			float alpha = 1f - (t / 0.5f);
			SetPanelAlpha(startupRoot, alpha);
			yield return null;
		}

		if (startupRoot != null) Destroy(startupRoot);

		StartGameLoginFlow();
	}

	// ==============================
	// Game Flow (Original Logic)
	// ==============================

	private void StartGameLoginFlow()
	{
		UnityEngine.Debug.Log("AuthScreenController.StartGameLoginFlow() called.");
		PlayerInfoScript.GetInstance().Login();
		LoadNextLevel();
	}

	private void LoadNextLevel()
	{
		busyIconController.ShowBusyIcon(true);
		SLOTGameSingleton<SLOTSceneManager>.GetInstance().LoadLevelAsync(NextSceneName, LoadLevelDoneCallback);
	}

	private void LoadLevelDoneCallback()
	{
		busyIconController.ShowBusyIcon(false);
	}

	// ==============================
	// Original Helper Methods
	// ==============================

	private void SocialLogin()
	{
		UnityEngine.Debug.Log("Doing SocialLogin");
		PlayerPrefs.DeleteKey("RetrySocialLogin");
		if (SocialManager.Instance.IsPlayerAuthenticated())
		{
			OnPlayerAuthenticated();
			return;
		}
		SocialManager.Instance.AuthenticatePlayer(true);
	}

	private void OnPlayerAuthenticated()
	{
		string @string = PlayerPrefs.GetString("SocialLogin", null);
		string text = SocialManager.Instance.PlayerIdentifierHash();
		if (!string.IsNullOrEmpty(@string) && @string != text)
		{
			PlayerInfoScript.ResetPlayerName();
		}
		PlayerPrefs.SetString("SocialLogin", text);
		SetRetrySocialLoginNextTime();
		if ((bool)DebugFlagsScript.GetInstance() && DebugFlagsScript.GetInstance().resetAchievements)
		{
			TFUtils.DebugLog("resetAchievements is true, attempting to reset...");
			SocialManager.Instance.ResetAllAchievements();
		}
		ClearAuthEvents();
		StartGameLoginFlow();
	}

	private void OnPlayerFailedToAuthenticate(string error)
	{
		UnityEngine.Debug.LogError(error);
		ConfirmPopupController.ClickCallback clickCallback = delegate(bool yes)
		{
			if (yes)
			{
				LoginOptionsTween.Play(true);
			}
			else
			{
				PlayerPrefs.DeleteKey("SocialLogin");
				PlayerPrefs.DeleteKey("RetrySocialLogin");
				PlayerPrefs.DeleteKey("user");
				PlayerPrefs.DeleteKey("pass");
				ClearAuthEvents();
				StartGameLoginFlow();
			}
		};
		StartCoroutine(CoroutineShowPopup(error + "\nRetry?", clickCallback));
	}

	private void OnPlayerCreateAccount()
	{
		ConfirmPopupController.ClickCallback clickCallback = delegate(bool yes)
		{
			if (yes)
			{
				WWW www = new WWW(SQSettings.SERVER_URL + "account/create?user=" + PlayerPrefs.GetString("user") + "&pass=" + PlayerPrefs.GetString("pass"));
				UnityEngine.Debug.Log("Attempting to create player account: " + www.url);
				while (!www.isDone) { }
				object response = null;
				try { response = MiniJSON.Json.Deserialize(www.text); }
				catch (Exception e) { OnPlayerFailedToAuthenticate(www.error); }
				UnityEngine.Debug.Log(response);
				if (response == null)
				{
					UnityEngine.Debug.Log(www.error);
					OnPlayerFailedToAuthenticate(www.error);
				}
				else
				{
					Dictionary<string, object> responseData = (Dictionary<string, object>)response;
					if (responseData.ContainsKey("success") && (bool)responseData["success"])
					{
						UnityEngine.Debug.Log("Account Created");
						SocialLogin();
					}
					else
					{
						UnityEngine.Debug.Log("Authentication failed");
						OnPlayerFailedToAuthenticate((string)responseData["message"]);
					}
				}
			}
			else
			{
				LoginOptionsTween.Play(true);
			}
		};
		StartCoroutine(CoroutineShowPopup("The account, '" + PlayerPrefs.GetString("user") + "' does not exist.\nWould you like to create it?", clickCallback));
	}

	private void AddAuthEvents()
	{
		SocialManager.Instance.playerAuthenticated += OnPlayerAuthenticated;
		SocialManager.Instance.playerFailedToAuthenticate += OnPlayerFailedToAuthenticate;
	}

	private void ClearAuthEvents()
	{
		SocialManager.Instance.playerAuthenticated -= OnPlayerAuthenticated;
		SocialManager.Instance.playerFailedToAuthenticate -= OnPlayerFailedToAuthenticate;
	}

	private void OnAgeGateDone(int playerAge)
	{
		PlayerPrefs.SetInt("PlayerAge", playerAge);
		if (PlayerInfoScript.GetInstance().IsUnderage)
		{
			PlayerPrefs.DeleteKey("SocialLogin");
			PlayerPrefs.DeleteKey("RetrySocialLogin");
			PlayerPrefs.DeleteKey("user");
			PlayerPrefs.DeleteKey("pass");
			Invoke("StartGameLoginFlow", 0.5f);
		}
		else
		{
			if (LoginOptionsTween != null) LoginOptionsTween.Play(true);
		}
	}

	private void OnLoginDone(string Username, string Password)
	{
		if (Username == string.Empty || Password == string.Empty)
		{
			ConfirmPopupController.ClickCallback clickCallback = delegate(bool yes)
			{
				if (yes) LoginOptionsTween.Play(true);
				else
				{
					PlayerPrefs.DeleteKey("SocialLogin");
					PlayerPrefs.DeleteKey("RetrySocialLogin");
					PlayerPrefs.DeleteKey("user");
					PlayerPrefs.DeleteKey("pass");
					ClearAuthEvents();
					StartGameLoginFlow();
				}
			};
			StartCoroutine(CoroutineShowPopup("No username or password provided.\nRetry?", clickCallback));
		}
		else
		{
			PlayerPrefs.SetString("user", Username);
			PlayerPrefs.SetString("pass", Password);
			WWW www = new WWW(SQSettings.SERVER_URL + "account/exists?user=" + PlayerPrefs.GetString("user"));
			UnityEngine.Debug.Log("Attempting to authenticate player: " + www.url);
			while (!www.isDone) { }
			if (www.text == "true") Invoke("SocialLogin", 0.5f);
			else if (www.text == "false") OnPlayerCreateAccount();
			else OnPlayerFailedToAuthenticate("Server did not respond.");
		}
	}

	private IEnumerator CoroutineShowPopup(string message, ConfirmPopupController.ClickCallback callback)
	{
		if (GeneralPopup == null || GeneralPopupShowTween == null)
		{
			if (callback != null)
			{
				yield return null;
				callback(false);
			}
			yield break;
		}
		bool hasResponse = false;
		bool confirmYes = false;
		ConfirmPopupController.ClickCallback interimCallback2 = null;
		interimCallback2 = delegate(bool yes)
		{
			ConfirmPopupController generalPopup2 = GeneralPopup;
			generalPopup2.OnSelect = (ConfirmPopupController.ClickCallback)Delegate.Remove(generalPopup2.OnSelect, interimCallback2);
			hasResponse = true;
			confirmYes = yes;
		};
		ConfirmPopupController generalPopup = GeneralPopup;
		generalPopup.OnSelect = (ConfirmPopupController.ClickCallback)Delegate.Combine(generalPopup.OnSelect, interimCallback2);
		GeneralPopup.Label = message;
		GeneralPopupShowTween.Play(true);
		while (!hasResponse)
		{
			yield return null;
		}
		yield return new WaitForSeconds(0.5f);
		if (callback != null)
		{
			callback(confirmYes);
		}
	}

	public static void SetRetrySocialLoginNextTime()
	{
		if (!PlayerInfoScript.GetInstance().IsUnderage)
		{
			PlayerPrefs.SetString("RetrySocialLogin", "true");
		}
	}

	private static void OnSocialLogout()
	{
		PlayerPrefs.DeleteKey("user");
		PlayerPrefs.DeleteKey("pass");
		PlayerPrefs.DeleteKey("RetrySocialLogin");
		PlayerPrefs.DeleteKey("SocialLogin");
	}
}
