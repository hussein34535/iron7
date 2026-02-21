using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using MiniJSON;
using UnityEngine;

/// <summary>
/// Lightweight Firebase Realtime Database REST API helper for Unity.
/// Supports GET, PUT, PATCH, POST, DELETE operations.
/// </summary>
public class FirebaseRESTHelper : MonoBehaviour
{
	private static FirebaseRESTHelper instance;

	public static FirebaseRESTHelper Instance
	{
		get
		{
			if (instance == null)
			{
				GameObject go = new GameObject("FirebaseRESTHelper");
				instance = go.AddComponent<FirebaseRESTHelper>();
				DontDestroyOnLoad(go);
			}
			return instance;
		}
	}

	public string BaseUrl
	{
		get { return SQSettings.FIREBASE_RTDB_URL; }
	}

	// ──────────────────────────────────────────────
	// Public API
	// ──────────────────────────────────────────────

	/// <summary>GET data from a path.</summary>
	public void Get(string path, Action<Dictionary<string, object>> onSuccess, Action<string> onError = null)
	{
		StartCoroutine(DoRequest("GET", path, null, onSuccess, onError));
	}

	/// <summary>PUT (overwrite) data at a path.</summary>
	public void Put(string path, Dictionary<string, object> data, Action<Dictionary<string, object>> onSuccess = null, Action<string> onError = null)
	{
		StartCoroutine(DoRequest("PUT", path, data, onSuccess, onError));
	}

	/// <summary>PATCH (update) data at a path.</summary>
	public void Patch(string path, Dictionary<string, object> data, Action<Dictionary<string, object>> onSuccess = null, Action<string> onError = null)
	{
		StartCoroutine(DoRequest("PATCH", path, data, onSuccess, onError));
	}

	/// <summary>POST (push) data to a path. Returns the generated key.</summary>
	public void Push(string path, Dictionary<string, object> data, Action<string> onKeyGenerated = null, Action<string> onError = null)
	{
		StartCoroutine(DoPush(path, data, onKeyGenerated, onError));
	}

	/// <summary>DELETE data at a path.</summary>
	public void Delete(string path, Action onSuccess = null, Action<string> onError = null)
	{
		StartCoroutine(DoDelete(path, onSuccess, onError));
	}

	// ──────────────────────────────────────────────
	// Coroutines
	// ──────────────────────────────────────────────

	private IEnumerator DoRequest(string method, string path, Dictionary<string, object> data,
		Action<Dictionary<string, object>> onSuccess, Action<string> onError)
	{
		string url = BaseUrl + "/" + path + ".json";
		WWW www = null;

		if (method == "GET")
		{
			www = new WWW(url);
		}
		else
		{
			string json = (data != null) ? Json.Serialize(data) : "{}";
			byte[] body = Encoding.UTF8.GetBytes(json);

			Dictionary<string, string> headers = new Dictionary<string, string>();
			headers["Content-Type"] = "application/json";

			if (method == "PATCH")
			{
				headers["X-HTTP-Method-Override"] = "PATCH";
			}

			www = new WWW(url, body, headers);
		}

		yield return www;

		if (!string.IsNullOrEmpty(www.error))
		{
			TFUtils.DebugLog("[Firebase] Error on " + method + " " + path + ": " + www.error);
			if (onError != null) onError(www.error);
		}
		else
		{
			TFUtils.DebugLog("[Firebase] " + method + " " + path + " => " + www.text);
			if (onSuccess != null)
			{
				object parsed = Json.Deserialize(www.text);
				Dictionary<string, object> dict = parsed as Dictionary<string, object>;
				if (dict == null)
				{
					dict = new Dictionary<string, object>();
					dict["_value"] = parsed;
				}
				onSuccess(dict);
			}
		}
	}

	private IEnumerator DoPush(string path, Dictionary<string, object> data,
		Action<string> onKeyGenerated, Action<string> onError)
	{
		string url = BaseUrl + "/" + path + ".json";
		string json = Json.Serialize(data);
		byte[] body = Encoding.UTF8.GetBytes(json);

		Dictionary<string, string> headers = new Dictionary<string, string>();
		headers["Content-Type"] = "application/json";

		WWW www = new WWW(url, body, headers);
		yield return www;

		if (!string.IsNullOrEmpty(www.error))
		{
			TFUtils.DebugLog("[Firebase] Push Error " + path + ": " + www.error);
			if (onError != null) onError(www.error);
		}
		else
		{
			TFUtils.DebugLog("[Firebase] Push " + path + " => " + www.text);
			if (onKeyGenerated != null)
			{
				Dictionary<string, object> result = (Dictionary<string, object>)Json.Deserialize(www.text);
				if (result != null && result.ContainsKey("name"))
				{
					onKeyGenerated((string)result["name"]);
				}
			}
		}
	}

	private IEnumerator DoDelete(string path, Action onSuccess, Action<string> onError)
	{
		string url = BaseUrl + "/" + path + ".json";

		Dictionary<string, string> headers = new Dictionary<string, string>();
		headers["X-HTTP-Method-Override"] = "DELETE";

		WWW www = new WWW(url, new byte[] { 0 }, headers);
		yield return www;

		if (!string.IsNullOrEmpty(www.error))
		{
			TFUtils.DebugLog("[Firebase] Delete Error " + path + ": " + www.error);
			if (onError != null) onError(www.error);
		}
		else
		{
			TFUtils.DebugLog("[Firebase] Deleted " + path);
			if (onSuccess != null) onSuccess();
		}
	}
}
