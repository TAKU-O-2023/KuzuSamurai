using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace KuzuSamurai.UI
{
    public class TutorialPanelUI : MonoBehaviour
    {
        [Header("Panel Root")]
        [SerializeField] GameObject panelRoot;

        [Header("Pages")]
        [SerializeField] GameObject[] pages;

        [Header("Buttons")]
        [SerializeField] Button prevButton;
        [SerializeField] Button nextButton;
        [SerializeField] Button closeButton;

        [Header("Page Text")]
        [SerializeField] TextMeshProUGUI pageText;

        int currentPage = 0;

        void Awake()
        {
            if (prevButton != null) prevButton.onClick.AddListener(PrevPage);
            if (nextButton != null) nextButton.onClick.AddListener(NextPage);
            if (closeButton != null) closeButton.onClick.AddListener(Close);

            RefreshPage();
        }

        void OnDestroy()
        {
            if (prevButton != null) prevButton.onClick.RemoveListener(PrevPage);
            if (nextButton != null) nextButton.onClick.RemoveListener(NextPage);
            if (closeButton != null) closeButton.onClick.RemoveListener(Close);
        }

        public void Open()
        {
            if (panelRoot != null)
                panelRoot.SetActive(true);

            currentPage = 0;
            RefreshPage();
        }

        public void Close()
        {
            if (panelRoot != null)
                panelRoot.SetActive(false);
        }

        void PrevPage()
        {
            if (pages == null || pages.Length == 0) return;

            currentPage--;
            if (currentPage < 0)
                currentPage = pages.Length - 1;

            RefreshPage();
        }

        void NextPage()
        {
            if (pages == null || pages.Length == 0) return;

            currentPage++;
            if (currentPage >= pages.Length)
                currentPage = 0;

            RefreshPage();
        }

        void RefreshPage()
        {
            if (pages == null || pages.Length == 0) return;

            for (int i = 0; i < pages.Length; i++)
            {
                if (pages[i] != null)
                    pages[i].SetActive(i == currentPage);
            }

            if (pageText != null)
                pageText.text = $"Page:{currentPage + 1}";
        }
    }
}