using System.Collections.Generic;
using UnityEngine;
using KuzuSamurai.UI;

namespace KuzuSamurai.Combat
{
    public class TimingGaugeService : MonoBehaviour
    {
        [SerializeField] TimingGaugeUI gaugePrefab;
        [SerializeField] Canvas uiCanvas;
        [SerializeField] Camera worldCamera;
        [SerializeField] Transform gaugeParent;
        readonly List<TimingGaugeUI> _active = new();

        public void Setup(Camera cam, Canvas canvas)
        {
            worldCamera = cam;
            uiCanvas = canvas;
        }

        public TimingGaugeUI Request(TimingGaugeRequest req)
        {
            if (gaugePrefab == null || uiCanvas == null) return null;

            Transform parent = gaugeParent != null ? gaugeParent : uiCanvas.transform;

            // ★ここで ui を作る
            var ui = Instantiate(gaugePrefab, parent);

            ui.Setup(req, worldCamera);
            ui.OnFinished += HandleFinished;

            _active.Add(ui);
            SortByPriority();

            return ui;
        }


void SortByPriority()
{
    _active.Sort((a, b) => b.Priority.CompareTo(a.Priority));

    for (int i = 0; i < _active.Count; i++)
    {
        _active[i].transform.SetSiblingIndex(i);
    }
}

        void HandleFinished(TimingGaugeUI ui)
        {
            ui.OnFinished -= HandleFinished;
            _active.Remove(ui);
        }

        public void CancelAll()
{
    for (int i = _active.Count - 1; i >= 0; i--)
    {
        if (_active[i] == null) continue;
        _active[i].Cancel();
    }
    _active.Clear();
}

    }
}