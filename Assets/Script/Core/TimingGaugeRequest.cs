using System;
using UnityEngine;

namespace KuzuSamurai.Combat
{
    public enum GaugeInputType { Tap, Flick, ChargeRelease, HoldTick }
    public enum GaugeAnchorType { FollowTransform, WorldPosition, ScreenPosition, UIRect }

    [Serializable]
    public class TimingGaugeRequest
    {
        public GaugeAnchorType anchorType = GaugeAnchorType.FollowTransform;

        public Transform followTarget;
        public Vector3 worldPos;
        public Vector2 screenPos;
        public RectTransform uiRect;

        public Vector3 worldOffset;
        public Vector2 uiOffset;

        public float durationSec = 0.8f;
        public float successFrom01 = 0.55f;
        public float successTo01 = 0.70f;
        public float graceWidth01 = 0f;   // 追加

        public GaugeInputType inputType = GaugeInputType.Tap;
        public int priority = 0;

        public Action onSuccess;
        // ★追加 0〜1 中心ほど1
        public Action<float> onSuccessWithQuality01;
        
                public Action onGraceSuccess;              // 追加
        public Action<float> onGraceSuccessWithQuality01; // 追加

        // ✅ 押したけど外した（早すぎ/遅すぎ）
        public Action onMiss;

        // ✅ 何も押さないまま時間切れ
        public Action onTimeout;
    }
}