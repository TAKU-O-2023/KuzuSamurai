using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using KuzuSamurai.Audio;
using KuzuSamurai.Core;
using System.Collections;

public class OpeningManager : MonoBehaviour
{
    [System.Serializable]
    public class OpeningPage
    {
        public GameObject root;   // ページ本体
        public GameObject jaRoot; // 日本語表示
        public GameObject enRoot; // 英語表示
    }

    [Header("Pages")]
    [SerializeField] OpeningPage[] pages;

    [Header("Fade")]
    [SerializeField] CanvasGroup fade;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button prevButton;
    [SerializeField] Button languageButton;
    [SerializeField] Button skipButton;   // ←追加
    [SerializeField] TMPro.TextMeshProUGUI languageButtonText;

    [Header("SE")]
    [SerializeField] string[] panelSeKeys;
    [SerializeField] string nextSeKey = "UI_Click";
    [SerializeField] string prevSeKey = "UI_Click";
    [SerializeField] string languageSeKey = "UI_Click";

    int currentIndex = 0;
    bool isTransitioning = false;
    bool ending = false;

    const string LANG_KEY = "GAME_LANG"; // 0=日本語 1=英語
    bool IsEnglish => PlayerPrefs.GetInt(LANG_KEY, 0) == 1;

    void Start()
    {
        SoundManager.Instance?.StopBGM(false);

        if (nextButton != null)
            nextButton.onClick.AddListener(OnNext);

        if (prevButton != null)
            prevButton.onClick.AddListener(OnPrev);

        if (languageButton != null)
            languageButton.onClick.AddListener(OnToggleLanguage);

if (skipButton != null)
    skipButton.onClick.AddListener(OnSkip);

        ShowPage(0, true);
        ApplyLanguageToAllPages();
        UpdateLanguageButtonText();
AdMobManager.Instance?.DestroyBanner();
    }

    void OnDestroy()
    {
        if (nextButton != null)
            nextButton.onClick.RemoveListener(OnNext);

        if (prevButton != null)
            prevButton.onClick.RemoveListener(OnPrev);

        if (languageButton != null)
            languageButton.onClick.RemoveListener(OnToggleLanguage);

        if (skipButton != null)
    skipButton.onClick.RemoveListener(OnSkip);
    }

    public void OnNext()
    {
        if (isTransitioning || ending) return;

        SoundManager.Instance?.PlaySE(nextSeKey);

        if (currentIndex >= pages.Length - 1)
        {
            FinishOpening();
            return;
        }

        StartCoroutine(ChangePage(currentIndex + 1));
    }

    public void OnPrev()
    {
        if (isTransitioning || ending) return;
        if (currentIndex <= 0) return;

        SoundManager.Instance?.PlaySE(prevSeKey);
        StartCoroutine(ChangePage(currentIndex - 1));
    }

    public void OnToggleLanguage()
    {
        if (isTransitioning || ending) return;

        SoundManager.Instance?.PlaySE(languageSeKey);

        int current = PlayerPrefs.GetInt(LANG_KEY, 0);
        int next = current == 0 ? 1 : 0;
        PlayerPrefs.SetInt(LANG_KEY, next);
        PlayerPrefs.Save();

        ApplyLanguageToAllPages();
        UpdateLanguageButtonText();
    }

public void OnSkip()
{
    if (isTransitioning || ending) return;

    SoundManager.Instance?.PlaySE(nextSeKey); // 好きなSEに変更OK
    FinishOpening();
}

    IEnumerator ChangePage(int nextIndex)
    {
        isTransitioning = true;

        yield return FadeOut();

        if (currentIndex >= 0 && currentIndex < pages.Length && pages[currentIndex].root != null)
            pages[currentIndex].root.SetActive(false);

        currentIndex = nextIndex;

        if (currentIndex >= 0 && currentIndex < pages.Length && pages[currentIndex].root != null)
            pages[currentIndex].root.SetActive(true);

        ApplyLanguageToPage(currentIndex);
        PlayPageSe(currentIndex);
        UpdateButtons();

        yield return FadeIn();

        isTransitioning = false;
    }

    void ShowPage(int index, bool immediate)
    {
        if (pages == null || pages.Length == 0) return;

        currentIndex = Mathf.Clamp(index, 0, pages.Length - 1);

        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i].root != null)
                pages[i].root.SetActive(i == currentIndex);
        }

        if (fade != null)
            fade.alpha = 0f;

        ApplyLanguageToAllPages();
        PlayPageSe(currentIndex);
        UpdateButtons();
    }

    void ApplyLanguageToAllPages()
    {
        if (pages == null) return;

        for (int i = 0; i < pages.Length; i++)
            ApplyLanguageToPage(i);
    }

    void ApplyLanguageToPage(int index)
    {
        if (pages == null) return;
        if (index < 0 || index >= pages.Length) return;

        bool isEnglish = IsEnglish;

        if (pages[index].jaRoot != null)
            pages[index].jaRoot.SetActive(!isEnglish);

        if (pages[index].enRoot != null)
            pages[index].enRoot.SetActive(isEnglish);
    }

    void UpdateLanguageButtonText()
    {
        if (languageButtonText == null) return;

        languageButtonText.text = IsEnglish ? "EN" : "JA";
    }

    void PlayPageSe(int index)
    {
        if (SoundManager.Instance == null) return;
        if (panelSeKeys == null) return;
        if (index < 0 || index >= panelSeKeys.Length) return;
        if (string.IsNullOrEmpty(panelSeKeys[index])) return;

        SoundManager.Instance.PlaySE(panelSeKeys[index]);
    }

    void UpdateButtons()
    {
        if (prevButton != null)
            prevButton.interactable = currentIndex > 0;

        if (nextButton != null)
            nextButton.interactable = true;
    }

    void FinishOpening()
    {
        if (ending) return;
        ending = true;

        PlayerPrefs.SetInt("OP_PLAYED", 1);
        PlayerPrefs.Save();

        string nextScene = string.IsNullOrEmpty(OpeningStore.ReturnSceneName)
            ? "Title"
            : OpeningStore.ReturnSceneName;

        SceneManager.LoadScene(nextScene);
    }

    IEnumerator FadeIn()
    {
        if (fade == null) yield break;

        fade.alpha = 1f;
        while (fade.alpha > 0f)
        {
            fade.alpha -= Time.deltaTime * 10f;
            yield return null;
        }
        fade.alpha = 0f;
    }

    IEnumerator FadeOut()
    {
        if (fade == null) yield break;

        fade.alpha = 0f;
        while (fade.alpha < 1f)
        {
            fade.alpha += Time.deltaTime * 10f;
            yield return null;
        }
        fade.alpha = 1f;
    }
}