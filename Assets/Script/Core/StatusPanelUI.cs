using UnityEngine;
using TMPro;

namespace KuzuSamurai.UI
{
    public class StatusPanelUI : MonoBehaviour
    {
        [Header("Pages")]
        [SerializeField] GameObject[] pageRoots;

        [Header("UI")]
        [SerializeField] TextMeshProUGUI pageText;
[SerializeField] EnemySlotView[] allSlots;

        int _pageIndex = 0;

        void OnEnable()
        {
    RefreshAll();
        }

        public void OnPrevPage()
        {
            if (pageRoots == null || pageRoots.Length == 0) return;

            _pageIndex--;
            if (_pageIndex < 0)
                _pageIndex = pageRoots.Length - 1;

            RefreshPage();
        }

        public void OnNextPage()
        {
            if (pageRoots == null || pageRoots.Length == 0) return;

            _pageIndex++;
            if (_pageIndex >= pageRoots.Length)
                _pageIndex = 0;

            RefreshPage();
        }

        void RefreshPage()
        {
            if (pageRoots == null || pageRoots.Length == 0)
            {
                if (pageText != null) pageText.text = "Page:0";
                return;
            }

            for (int i = 0; i < pageRoots.Length; i++)
            {
                if (pageRoots[i] != null)
                    pageRoots[i].SetActive(i == _pageIndex);
            }

            if (pageText != null)
                pageText.text = $"Page:{_pageIndex + 1}";
        }

        public void RefreshAll()
{
    foreach (var slot in allSlots)
    {
        if (slot != null)
            slot.Refresh();
    }
}
    }
}