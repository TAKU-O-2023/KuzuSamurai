using System.Collections;
using UnityEngine;
using TMPro;
using KuzuSamurai.Data;
using KuzuSamurai.Combat;
using KuzuSamurai.Core;
using UnityEngine.UI;

namespace KuzuSamurai.UI
{
    public class UIManager : MonoBehaviour
    {
        [Header("Refs")]
        public KuzuSystem Kuzu;

        [Header("Texts")]
        [SerializeField] TextMeshProUGUI pointText;
        [SerializeField] TextMeshProUGUI gaugeText;
        [SerializeField] TextMeshProUGUI hpText;
        [SerializeField] TextMeshProUGUI enemyHpText;
        [SerializeField] TextMeshProUGUI timeText;

        [Header("Stage Number")]
        [SerializeField] TextMeshProUGUI stageNumNumText;
        [SerializeField] TextMeshProUGUI stageNumSlashDenText;
        [SerializeField] bool numeratorRed = true;
        [SerializeField] Color numeratorColor = Color.red;

        [Header("Stage Number Anim")]
        [SerializeField] float stageNumFontAdd = 10f;
        [SerializeField] float stageNumAnimSec = 0.12f;

        [Header("Big Text")]
        [SerializeField] TextMeshProUGUI bigText;
        [SerializeField] TextMeshProUGUI bigTextKuzuP;
        [SerializeField] float bigTextShowSec = 0.6f;

        [Header("Big Text CountUp")]
        [SerializeField] float countUpDurationSec = 0.18f;
        [SerializeField] int countUpMinSteps = 12;

        [Header("Big Text Combo")]
        [SerializeField] GameObject bigComboRoot;
        [SerializeField] TextMeshProUGUI bigComboText;

        [Header("Big Text Timing")]
        [SerializeField] GameObject bigTimingRoot;
        [SerializeField] TextMeshProUGUI bigTimingText;

        [Header("Big Text Pinch")]
        [SerializeField] GameObject bigPinchRoot;
        [SerializeField] TextMeshProUGUI bigPinchText;

[Header("Big Text Perfect")]
[SerializeField] GameObject bigPerfectRoot;
[SerializeField] TextMeshProUGUI bigPerfectText;
Coroutine _bigPerfectRoutine;

        [Header("Run To Next")]
        [SerializeField] Animator playerAnimator;
        [SerializeField] Animator runBgAnimator;
        [SerializeField] Animator backgroundAnimator;

        [Header("State Names")]
        [SerializeField] string playerRunState = "Samurai_Run";
        [SerializeField] string playerIdleState = "Samurai_Idle";
        [SerializeField] string bgRunState = "BG_Run";
        [SerializeField] string bgIdleState = "BG_Idle";

        [Header("Run Duration")]
        [SerializeField] float runDurationSec = 0.8f;

        [Header("Damage UI")]
        [SerializeField] GameObject damageRoot;
        [SerializeField] TextMeshProUGUI damageValueText;

        [Header("Player HP View")]
        [SerializeField] PlayerHPView playerHpView;

        [Header("Combo HUD")]
        [SerializeField] GameObject comboRoot;
        [SerializeField] TextMeshProUGUI comboNumText;
        [SerializeField] float comboFontAdd = 10f;
        [SerializeField] float comboAnimSec = 0.12f;

        [Header("Pinch HUD")]
        [SerializeField] GameObject pinchRoot;

        [Header("Kuzu Gauge HUD")]
        [SerializeField] KuzuGaugeView kuzuGaugeView;
        [SerializeField] float kuzuGaugeAnimSec = 0.25f;

        [Header("BigText Image Anim")]
        [SerializeField] GameObject bigTextImageAnimRoot;
        [SerializeField] Animator bigTextImageAnimAnimator;
        [SerializeField] Image[] bigTextAnimParts;
        [SerializeField] GameObject bigTextGiri;

        [Header("BigText Image Colors")]
        [SerializeField] Color timingColorGrace = Color.red;
        [SerializeField] Color timingColor50 = new Color(1f, 0.45f, 0.45f);
        [SerializeField] Color timingColor55 = new Color(1f, 0.65f, 0.2f);
        [SerializeField] Color timingColor70 = Color.yellow;
        [SerializeField] Color timingColor90 = new Color(1f, 0.9f, 0.4f);
        [SerializeField] Color timingColor100 = new Color(1f, 0.84f, 0f);

        Coroutine _bigImageRoutine;

        [Header("Pause")]
        [SerializeField] UnityEngine.UI.Button pauseButton;

        Coroutine _bigRoutineA;
        Coroutine _bigRoutineB;
        Coroutine _bigComboRoutine;
        Coroutine _bigTimingRoutine;
        Coroutine _bigPinchRoutine;

        int _displayedPoint;
        Coroutine _pointRoutine;

        int _lastStageNum = -1;
        Coroutine _stageNumRoutine;
        float _baseStageFontSize;

        int _lastCombo = -1;
        float _baseComboFontSize;
        Coroutine _comboRoutine;

        int _displayedGaugePercent;
        Coroutine _gaugeRoutine;

        [Header("Kuzu Musou")]
        [SerializeField] GameObject kuzuGaugeMaxButton;
        [SerializeField] GameObject cutInKuzuMax;
        [SerializeField] Animator cutInKuzuMaxAnimator;
        [SerializeField] string cutInKuzuMaxState = "CutInKuzuMax_In";
        [SerializeField] float cutInKuzuMaxAnimSec = 0.5f;

        [Header("Musou Result Popup")]
        [SerializeField] RectTransform kuzuGaugeSuccess;
        [SerializeField] RectTransform kuzuGaugeFailure;
        [SerializeField] float musouPopupShowSec = 0.25f;

[Header("Big Text Musou")]
[SerializeField] GameObject bigMusouRoot;
[SerializeField] TextMeshProUGUI bigMusouText;
Coroutine _bigMusouRoutine;
        void Awake()
        {
            if (stageNumNumText != null)
                _baseStageFontSize = stageNumNumText.fontSize;

            if (numeratorRed && stageNumNumText != null)
                stageNumNumText.color = numeratorColor;

            if (damageRoot != null)
                damageRoot.SetActive(false);

            if (comboNumText != null)
                _baseComboFontSize = comboNumText.fontSize;

            if (comboRoot != null)
                comboRoot.SetActive(true);

            if (pinchRoot != null)
                pinchRoot.SetActive(false);

            if (bigComboRoot != null) bigComboRoot.SetActive(false);
            if (bigTimingRoot != null) bigTimingRoot.SetActive(false);
            if (bigPinchRoot != null) bigPinchRoot.SetActive(false);
            if (bigTextGiri != null) bigTextGiri.SetActive(false);

            _displayedGaugePercent = 0;
            if (kuzuGaugeView != null && Kuzu != null)
                kuzuGaugeView.SetGauge(_displayedGaugePercent, Kuzu.GaugeMaxPercent);

            if (bigTextImageAnimRoot != null) bigTextImageAnimRoot.SetActive(false);
            if (kuzuGaugeMaxButton != null) kuzuGaugeMaxButton.SetActive(false);
            if (cutInKuzuMax != null) cutInKuzuMax.SetActive(false);
            if (bigMusouRoot != null) bigMusouRoot.SetActive(false);
if (bigPerfectRoot != null) bigPerfectRoot.SetActive(false);
        }

        public void Refresh(StageConfig stage, PlayerController p, EnemyController e, float timeLeft)
        {
            if (Kuzu == null) return;
            if (stage == null || p == null || e == null) return;

            if (_pointRoutine == null)
                _displayedPoint = Kuzu.KuzuPoint;

            if (pointText) pointText.text = $"クズ {_displayedPoint}";
            if (gaugeText) gaugeText.text = $"ゲージ {Mathf.RoundToInt(Kuzu.KuzuGauge01 * 100f)}%";

            if (hpText) hpText.text = $"侍HP {p.Hp}";
            if (enemyHpText) enemyHpText.text = $"鬼HP {e.Hp}/{e.MaxHp}";
            if (timeText) timeText.text = $"残り {timeLeft:0.0}s";

            if (playerHpView != null)
                playerHpView.SetHP(p.Hp, p.MaxHp);

            if (kuzuGaugeView != null)
            {
                if (_pointRoutine == null)
                {
                    AnimateKuzuGaugeTo(Kuzu.GaugePercent, kuzuGaugeAnimSec);
                }
            }
        }

        public void SetStageNumber(int currentIndex, int total)
{
    if (stageNumNumText == null) return;

    if (stageNumSlashDenText != null)
        stageNumSlashDenText.text = (total < 0) ? "/∞" : $"/{total}";

    if (_lastStageNum == currentIndex)
        return;

    _lastStageNum = currentIndex;
    stageNumNumText.text = $"{currentIndex}";

    if (_stageNumRoutine != null)
        StopCoroutine(_stageNumRoutine);

    _stageNumRoutine = StartCoroutine(StageNumPunchRoutine());
}

        IEnumerator StageNumPunchRoutine()
        {
            float upTime = Mathf.Max(0.01f, stageNumAnimSec);
            float downTime = Mathf.Max(0.01f, stageNumAnimSec);
            float targetSize = _baseStageFontSize + stageNumFontAdd;

            float t = 0f;

            while (t < upTime)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / upTime);
                stageNumNumText.fontSize = Mathf.Lerp(_baseStageFontSize, targetSize, k);
                yield return null;
            }

            t = 0f;

            while (t < downTime)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / downTime);
                stageNumNumText.fontSize = Mathf.Lerp(targetSize, _baseStageFontSize, k);
                yield return null;
            }

            stageNumNumText.fontSize = _baseStageFontSize;
            _stageNumRoutine = null;
        }

        public void ShowBigPercent(int percent)
        {
            if (bigText == null) return;

            if (_bigRoutineA != null) StopCoroutine(_bigRoutineA);
            _bigRoutineA = StartCoroutine(CountUpTextOnlyRoutine(bigText, 0, percent, "%", ""));
        }

        public void ShowBigKuzuP(int p)
        {
            if (bigTextKuzuP == null) return;

            if (_bigRoutineB != null) StopCoroutine(_bigRoutineB);
            _bigRoutineB = StartCoroutine(CountUpTextOnlyRoutine(bigTextKuzuP, 0, p, "P", "+"));
        }

        public void ShowBigTiming(int timingPercent)
        {
            if (bigTimingRoot == null || bigTimingText == null) return;

            if (_bigTimingRoutine != null) StopCoroutine(_bigTimingRoutine);
            _bigTimingRoutine = StartCoroutine(CountUpRootTextRoutine(bigTimingRoot, bigTimingText, 0, timingPercent, "%", ""));
        }

        public void ShowBigCombo(int comboPercent)
        {
            if (bigComboRoot == null || bigComboText == null) return;

            if (_bigComboRoutine != null) StopCoroutine(_bigComboRoutine);
            _bigComboRoutine = StartCoroutine(CountUpRootTextRoutine(bigComboRoot, bigComboText, 0, comboPercent, "%", "+"));
        }

        public void ShowBigPinch(int pinchPercent)
        {
            if (bigPinchRoot == null || bigPinchText == null) return;

            if (_bigPinchRoutine != null) StopCoroutine(_bigPinchRoutine);
            _bigPinchRoutine = StartCoroutine(CountUpRootTextRoutine(bigPinchRoot, bigPinchText, 0, pinchPercent, "%", "+"));
        }

        public void HideBigPinch()
        {
            if (bigPinchRoot == null) return;
            if (_bigPinchRoutine != null) StopCoroutine(_bigPinchRoutine);
            bigPinchRoot.SetActive(false);
            _bigPinchRoutine = null;
        }

        IEnumerator CountUpTextOnlyRoutine(TextMeshProUGUI target, int from, int to, string suffix, string prefix)
        {
            if (target == null) yield break;

            target.gameObject.SetActive(true);

            float duration = Mathf.Max(0.05f, countUpDurationSec);
            float elapsed = 0f;
            int lastValue = int.MinValue;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                int v = Mathf.RoundToInt(Mathf.Lerp(from, to, t));

                if (v != lastValue)
                {
                    lastValue = v;
                    target.text = $"{prefix}{v}{suffix}";
                }

                yield return null;
            }

            target.text = $"{prefix}{to}{suffix}";

/*
            float showElapsed = 0f;
            float showDur = Mathf.Max(0.05f, bigTextShowSec);

            while (showElapsed < showDur)
            {
                showElapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            target.gameObject.SetActive(false);
*/
            if (target == bigText) _bigRoutineA = null;
            if (target == bigTextKuzuP) _bigRoutineB = null;
        }

        IEnumerator CountUpRootTextRoutine(GameObject root, TextMeshProUGUI text, int from, int to, string suffix, string prefix)
        {
            if (root == null || text == null) yield break;

            root.SetActive(true);

            float duration = Mathf.Max(0.05f, countUpDurationSec);
            float elapsed = 0f;
            int lastValue = int.MinValue;

            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsed / duration);

                int v = Mathf.RoundToInt(Mathf.Lerp(from, to, t));

                if (v != lastValue)
                {
                    lastValue = v;
                    text.text = $"{prefix}{v}{suffix}";
                }

                yield return null;
            }

            text.text = $"{prefix}{to}{suffix}";

/*
            float showElapsed = 0f;
            float showDur = Mathf.Max(0.05f, bigTextShowSec);

            while (showElapsed < showDur)
            {
                showElapsed += Time.unscaledDeltaTime;
                yield return null;
            }

            root.SetActive(false);
*/
            if (root == bigComboRoot) _bigComboRoutine = null;
            if (root == bigTimingRoot) _bigTimingRoutine = null;
            if (root == bigPinchRoot) _bigPinchRoutine = null;
            if (root == bigMusouRoot) _bigMusouRoutine = null;
            if (root == bigPerfectRoot) _bigPerfectRoutine = null;

        }

        public void AnimatePointIncrease(int newValue)
        {
            if (pointText == null) return;

            if (_pointRoutine != null)
                StopCoroutine(_pointRoutine);

            _pointRoutine = StartCoroutine(PointCountUpRoutine(_displayedPoint, newValue));
        }

        IEnumerator PointCountUpRoutine(int from, int to)
        {
            int steps = 24;
            float t = 0f;

            int gaugeFrom = _displayedGaugePercent;
            int gaugeTo = (Kuzu != null) ? Kuzu.GaugePercent : gaugeFrom;

            for (int i = 0; i < steps; i++)
            {
                t = (i + 1) / (float)steps;

                _displayedPoint = Mathf.RoundToInt(Mathf.Lerp(from, to, t));
                if (pointText) pointText.text = $"クズ {_displayedPoint}";

                _displayedGaugePercent = Mathf.RoundToInt(Mathf.Lerp(gaugeFrom, gaugeTo, t));
                if (kuzuGaugeView != null)
                    kuzuGaugeView.SetGauge(_displayedGaugePercent, Kuzu != null ? Kuzu.GaugeMaxPercent : 1000);

                yield return null;
            }

            _displayedPoint = to;
            if (pointText) pointText.text = $"クズ {_displayedPoint}";

            _displayedGaugePercent = gaugeTo;
            if (kuzuGaugeView != null)
                kuzuGaugeView.SetGauge(_displayedGaugePercent, Kuzu != null ? Kuzu.GaugeMaxPercent : 1000);

            _pointRoutine = null;
        }

        void AnimateKuzuGaugeTo(int targetPercent, float sec)
        {
            int maxGauge = (Kuzu != null) ? Kuzu.GaugeMaxPercent : 1000;
            targetPercent = Mathf.Clamp(targetPercent, 0, Mathf.Max(1, maxGauge));

            if (_displayedGaugePercent == 0 && Kuzu != null && Kuzu.GaugePercent == 0)
            {
                _displayedGaugePercent = 0;
                kuzuGaugeView.SetGauge(_displayedGaugePercent, Kuzu != null ? Kuzu.GaugeMaxPercent : 1000);
                return;
            }

            if (_gaugeRoutine != null)
                StopCoroutine(_gaugeRoutine);

            _gaugeRoutine = StartCoroutine(KuzuGaugeLerpRoutine(_displayedGaugePercent, targetPercent, sec));
        }

        IEnumerator KuzuGaugeLerpRoutine(int from, int to, float sec)
        {
            if (kuzuGaugeView == null)
            {
                _gaugeRoutine = null;
                yield break;
            }

            sec = Mathf.Max(0.01f, sec);

            float t = 0f;
            while (t < sec)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / sec);

                _displayedGaugePercent = Mathf.RoundToInt(Mathf.Lerp(from, to, k));
                kuzuGaugeView.SetGauge(
                    _displayedGaugePercent,
                    Kuzu != null ? Kuzu.GaugeMaxPercent : 1000
                );

                yield return null;
            }

            _displayedGaugePercent = to;
            kuzuGaugeView.SetGauge(
                _displayedGaugePercent,
                Kuzu != null ? Kuzu.GaugeMaxPercent : 1000
            );

            _gaugeRoutine = null;
        }

        public void ShowDamageIcon(int dmg)
        {
            if (damageRoot == null) return;

            damageRoot.SetActive(true);

            if (damageValueText != null)
                damageValueText.text = dmg.ToString();
        }

        public void HideDamageIcon()
        {
            if (damageRoot == null) return;
            damageRoot.SetActive(false);
        }

        public IEnumerator PlayRunToNext()
        {
            if (playerAnimator && !string.IsNullOrEmpty(playerRunState))
                playerAnimator.Play(playerRunState, 0, 0f);

            if (runBgAnimator && !string.IsNullOrEmpty(bgRunState))
                runBgAnimator.Play(bgRunState, 0, 0f);
            else
                PlayBackgroundRun(true);

            yield return new WaitForSeconds(runDurationSec);

            if (runBgAnimator && !string.IsNullOrEmpty(bgIdleState))
                runBgAnimator.Play(bgIdleState, 0, 0f);
            else
                PlayBackgroundRun(false);

            if (playerAnimator && !string.IsNullOrEmpty(playerIdleState))
                playerAnimator.Play(playerIdleState, 0, 0f);
        }

        public void PlayBackgroundRun(bool run)
        {
            if (backgroundAnimator == null) return;

            if (run) backgroundAnimator.Play(bgRunState, 0, 0f);
            else backgroundAnimator.Play(bgIdleState, 0, 0f);
        }

        public void SetCombo(int combo)
        {
            if (comboRoot == null || comboNumText == null) return;

            comboRoot.SetActive(true);

            combo = Mathf.Max(0, combo);

            if (_lastCombo == combo) return;
            _lastCombo = combo;

            comboNumText.text = combo.ToString();

            if (_comboRoutine != null)
                StopCoroutine(_comboRoutine);

            if (combo > 0)
                _comboRoutine = StartCoroutine(ComboPunch());
        }

        IEnumerator ComboPunch()
        {
            float up = Mathf.Max(0.01f, comboAnimSec);
            float down = Mathf.Max(0.01f, comboAnimSec);

            float target = _baseComboFontSize + comboFontAdd;

            float t = 0f;

            while (t < up)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / up);
                comboNumText.fontSize = Mathf.Lerp(_baseComboFontSize, target, k);
                yield return null;
            }

            t = 0f;

            while (t < down)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / down);
                comboNumText.fontSize = Mathf.Lerp(target, _baseComboFontSize, k);
                yield return null;
            }

            comboNumText.fontSize = _baseComboFontSize;
            _comboRoutine = null;
        }

        public void SetPinch(bool on)
        {
            if (pinchRoot == null) return;
            pinchRoot.SetActive(on);
        }

        public void ShowBigTimingImage(int timingPercent)
        {
            ShowBigTimingImageAnim(timingPercent, false);
        }

        public void ShowBigTimingImageGrace()
        {
            ShowBigTimingImageAnim(0, true);
        }

        void ShowBigTimingImageAnim(int timingPercent, bool isGrace)
        {
            if (bigTextImageAnimRoot == null) return;

            Color c = PickTimingAnimColor(timingPercent, isGrace);
            ApplyTimingAnimColor(c);

            bigTextImageAnimRoot.SetActive(true);

            if (bigTextImageAnimAnimator != null)
            {
                bigTextImageAnimAnimator.Rebind();
                bigTextImageAnimAnimator.Update(0f);
                bigTextImageAnimAnimator.Play(0, 0, 0f);
            }

            if (_bigImageRoutine != null) StopCoroutine(_bigImageRoutine);
            _bigImageRoutine = StartCoroutine(HideBigImageAnimAfter(bigTextShowSec));
        }

        Color PickTimingAnimColor(int p, bool isGrace)
        {
            if (isGrace) return timingColorGrace;

            if (p >= 98) return timingColor100;
            if (p >= 90) return timingColor90;
            if (p >= 70) return timingColor70;
            if (p >= 55) return timingColor55;
            if (p >= 50) return timingColor50;

            return timingColorGrace;
        }

        void ApplyTimingAnimColor(Color c)
        {
            if (bigTextAnimParts == null) return;

            for (int i = 0; i < bigTextAnimParts.Length; i++)
            {
                if (bigTextAnimParts[i] != null)
                    bigTextAnimParts[i].color = c;
            }
        }

        public void ShowKuzuGaugeMaxButton(bool show)
        {
            if (kuzuGaugeMaxButton != null)
                kuzuGaugeMaxButton.SetActive(show);
        }

        public void ShowCutInKuzuMax(bool show)
        {
            if (cutInKuzuMax != null)
                cutInKuzuMax.SetActive(show);
        }

        public void ForceRefreshKuzuGauge()
        {
            if (Kuzu == null || kuzuGaugeView == null) return;

            if (_gaugeRoutine != null)
            {
                StopCoroutine(_gaugeRoutine);
                _gaugeRoutine = null;
            }

            if (_pointRoutine != null)
            {
                StopCoroutine(_pointRoutine);
                _pointRoutine = null;
            }

            _displayedGaugePercent = Kuzu.GaugePercent;
            kuzuGaugeView.SetGauge(_displayedGaugePercent, Kuzu.GaugeMaxPercent);

            if (gaugeText != null)
                gaugeText.text = $"ゲージ {Mathf.RoundToInt(Kuzu.KuzuGauge01 * 100f)}%";
        }

        public void SetPauseButtonInteractable(bool interactable)
        {
            if (pauseButton == null) return;
            pauseButton.interactable = interactable;
        }

        IEnumerator HideBigImageAnimAfter(float sec)
        {
            float t = 0f;
            sec = Mathf.Max(0.05f, sec);

            while (t < sec)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }

            if (bigTextImageAnimRoot != null)
                bigTextImageAnimRoot.SetActive(false);

            _bigImageRoutine = null;
        }

        public IEnumerator PlayCutInKuzuMax()
        {
            if (cutInKuzuMax != null)
                cutInKuzuMax.SetActive(true);

            if (cutInKuzuMaxAnimator != null && !string.IsNullOrEmpty(cutInKuzuMaxState))
                cutInKuzuMaxAnimator.Play(cutInKuzuMaxState, 0, 0f);

            float t = 0f;
            while (t < cutInKuzuMaxAnimSec)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }
        }

        public IEnumerator ShowMusouJudge(bool success, Vector3 worldPos, Camera cam)
        {
            RectTransform target = success ? kuzuGaugeSuccess : kuzuGaugeFailure;
            if (target == null) yield break;

            if (kuzuGaugeSuccess != null) kuzuGaugeSuccess.gameObject.SetActive(false);
            if (kuzuGaugeFailure != null) kuzuGaugeFailure.gameObject.SetActive(false);

            target.gameObject.SetActive(true);

            var canvas = target.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                Camera useCam = null;
                if (canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    useCam = canvas.worldCamera != null ? canvas.worldCamera : cam;

                RectTransform canvasRect = canvas.transform as RectTransform;
                Vector3 sp = cam != null ? cam.WorldToScreenPoint(worldPos) : worldPos;

                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    canvasRect,
                    new Vector2(sp.x, sp.y),
                    useCam,
                    out var localPos
                );

                target.anchoredPosition = localPos;
            }

            float t = 0f;
            while (t < musouPopupShowSec)
            {
                t += Time.unscaledDeltaTime;
                yield return null;
            }

            target.gameObject.SetActive(false);
        }

public void ShowBigGiri()
{
    if (bigTextGiri == null) return;
    bigTextGiri.SetActive(true);
}

public void HideBigGiri()
{
    if (bigTextGiri == null) return;
    bigTextGiri.SetActive(false);
}

IEnumerator HideGiriRoutine()
{
    yield return new WaitForSeconds(0.5f);
    if (bigTextGiri != null)
        bigTextGiri.SetActive(false);
}

public void HideAllBigTexts()
{
    if (_bigRoutineA != null) StopCoroutine(_bigRoutineA);
    if (_bigRoutineB != null) StopCoroutine(_bigRoutineB);
    if (_bigComboRoutine != null) StopCoroutine(_bigComboRoutine);
    if (_bigTimingRoutine != null) StopCoroutine(_bigTimingRoutine);
    if (_bigPinchRoutine != null) StopCoroutine(_bigPinchRoutine);
    if (_bigImageRoutine != null) StopCoroutine(_bigImageRoutine);
if (_bigPerfectRoutine != null) StopCoroutine(_bigPerfectRoutine);

    _bigRoutineA = null;
    _bigRoutineB = null;
    _bigComboRoutine = null;
    _bigTimingRoutine = null;
    _bigPinchRoutine = null;
    _bigImageRoutine = null;
_bigPerfectRoutine = null;

    if (bigText != null) bigText.gameObject.SetActive(false);
    if (bigTextKuzuP != null) bigTextKuzuP.gameObject.SetActive(false);

    if (bigComboRoot != null) bigComboRoot.SetActive(false);
    if (bigTimingRoot != null) bigTimingRoot.SetActive(false);
    if (bigPinchRoot != null) bigPinchRoot.SetActive(false);

    if (bigTextImageAnimRoot != null) bigTextImageAnimRoot.SetActive(false);

    if (_bigMusouRoutine != null) StopCoroutine(_bigMusouRoutine);
_bigMusouRoutine = null;

if (bigMusouRoot != null) bigMusouRoot.SetActive(false);
if (bigPerfectRoot != null) bigPerfectRoot.SetActive(false);

}

public void ShowBigMusou(int count)
{
    if (bigMusouRoot == null || bigMusouText == null) return;

    if (_bigMusouRoutine != null) StopCoroutine(_bigMusouRoutine);
    _bigMusouRoutine = StartCoroutine(CountUpRootTextRoutine(bigMusouRoot, bigMusouText, 0, count, "回", ""));
}

public void ShowBigPerfect(int perfectPercent)
{
    if (bigPerfectRoot == null || bigPerfectText == null) return;

    if (_bigPerfectRoutine != null) StopCoroutine(_bigPerfectRoutine);
    _bigPerfectRoutine = StartCoroutine(
        CountUpRootTextRoutine(bigPerfectRoot, bigPerfectText, 0, perfectPercent, "%", "+")
    );
}

public void HideBigPerfect()
{
    if (bigPerfectRoot == null) return;
    if (_bigPerfectRoutine != null) StopCoroutine(_bigPerfectRoutine);
    bigPerfectRoot.SetActive(false);
    _bigPerfectRoutine = null;
}

    }
}