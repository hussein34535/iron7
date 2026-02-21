using UnityEngine;
using System.Collections;

public class LanguageSelectionController : MonoBehaviour
{
    public GameObject languagePanel;
    private bool showGUI = false;

    void Start()
    {
        // OLD UI DISABLED - handled by AuthScreenController now
        showGUI = false;
        if (languagePanel != null)
        {
            languagePanel.SetActive(false);
        }
    }
}
