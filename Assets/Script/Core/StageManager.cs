using System.Collections;
using UnityEngine;
using KuzuSamurai.Data;
using KuzuSamurai.UI;
using KuzuSamurai.Audio;

namespace KuzuSamurai.Combat
{
    public class StageManager : MonoBehaviour
    {
        enum Phase
        {
            Intro,
            Battle,
            RunToNext,
            GameOver
        }

        [Header("Refs")]
        [SerializeField] PlayerController player;
        [SerializeField] EnemyController enemy;
        [SerializeField] TimingGaugeService gaugeService;
        [SerializeField] UIManager ui;
        [SerializeField] EffectDirector effect;

        [Header("Config")]
        public StageConfig stage;

        [Header("Timing")]
        [SerializeField] float entryWaitSec = 0.8f;

        [Header("Gauge Anchor")]
        [SerializeField] Transform playerGaugeAnchor;

        [Header("Damage Anchor")]
        [SerializeField] Transform playerDamageAnchor;

        [Header("CutIn")]
        [SerializeField] Sprite successCutin;
        [SerializeField] Sprite failCutin;
        [SerializeField] string successCutinText = "クズ斬り";
        [SerializeField] string failCutinText = "失敗";
        [SerializeField] bool useCutinOnSuccess = true;
        [SerializeField] bool useCutinOnFail = false;
        [SerializeField] UnityEngine.UI.Image cutinTextImageUI;

        [Header("Success Score (Timing %)")]
        [SerializeField] int minPercent = 50;
        [SerializeField] int maxPercent = 100;

        [Header("Combo Bonus")]
        [SerializeField] float comboBonusPerStep = 0.10f;
        [SerializeField] int comboMax = 99;

        [Header("Pinch Bonus")]
        [SerializeField] float pinchHp01 = 0.10f;
        [SerializeField] float pinchBonus = 0.30f;

[Header("Perfect Bonus")]
[SerializeField] int perfectBonusPercent = 50;
[SerializeField] int perfectTimingThreshold = 100;

        [Header("Play Mode")]
        [SerializeField] PlayMode playMode = PlayMode.Short;
        EnemyStage1Driver _pausedDriver;

        [Header("Musou Gauge Anchors")]
        [SerializeField] Transform musouLeftAnchor;
        [SerializeField] Transform musouRightAnchor;
        [SerializeField] Transform musouCenterAnchor;

        [System.Serializable]
        public class SuccessVariant
        {
            public int id;
            public Sprite cutinSprite;
            public string cutinText;
            public Sprite cutinTextImage;
            public string playerAttackState;
        }

        [Header("Success Variants")]
        [SerializeField] SuccessVariant[] successVariants;

        int _lastSuccessVariantIndex = -1;

        float _timeLeft;
        bool _ended;

        int _enemyIndex;
        EnemyConfig _currentEnemyCfg;

        TimingGaugeUI _activeGauge;
        Phase _phase;

        bool _pendingTimeoutDamage;
        bool _hitEventPassedThisCycle;

        int _pendingPointTarget = -1;

        int _combo;
        bool _pinch;

        int _pendingTimingPercent;
        int _pendingComboPercent;
        int _pendingPinchPercent;
        int _pendingTotalPercent;
        int _pendingAddP;
int _pendingPerfectPercent;
int _pendingGaugePercent;
        bool _musouReady;
        bool _musouRunning;
        bool _musouConsumed;
        bool _pendingPerfect;

        int _musouSuccessCount;
        int _musouTotalPercent;
        int _musouAddP;
        int _musouStepIndex;

        [Header("Musou Difficulty")]
        [SerializeField] float musouRangeShrink = 0.04f;
        [SerializeField] float musouSpeedUp = 0.06f;
        [SerializeField] float musouMinRange = 0.1f;
        [SerializeField] float musouMinDuration = 0.5f;

        int _lastRandomEnemyIndex = -1;

        [Header("Grace Success CutIn")]
        [SerializeField] Sprite graceCutin;
        [SerializeField] string graceCutinText = "クズ斬り";
        [SerializeField] UnityEngine.UI.Image graceCutinTextImageUI;
        [SerializeField] Sprite graceCutinTextImage;
        [SerializeField] string graceAttackState = "Samurai_Attack_Giri";

        public void StartStage(StageConfig cfg)
        {
            Time.timeScale = 1f;
            
    AdMobManager.Instance?.DestroyBanner();
            stage = cfg;
            playMode = cfg.playMode;
            _ended = false;

            if (StageStore.RestartFromCheckpoint)
            {
                _enemyIndex = Mathf.Clamp(
                    StageStore.RestartEnemyIndex,
                    0,
                    (stage != null && stage.enemyOrder != null && stage.enemyOrder.Length > 0)
                        ? stage.enemyOrder.Length - 1
                        : 0
                );
            }
            else
            {
                _enemyIndex = 0;
            }

            _timeLeft = Mathf.Max(0.1f, stage.timeLimitSec);

            ui.Kuzu.Setup();
            player.Setup(stage.playerMaxHp);

            if (StageStore.RestartFromCheckpoint)
            {
                ui.Kuzu.RestoreState(
                    StageStore.CarryKuzuPoint,
                    StageStore.CarryGaugePercent
                );

                _combo = StageStore.CarryCombo;
            }
            else
            {
                _combo = 0;
            }

            if (ui != null) ui.SetCombo(_combo);

            _phase = Phase.Intro;

            CancelActiveGauge();
            _pendingTimeoutDamage = false;
            _hitEventPassedThisCycle = false;

            StageStore.RestartFromCheckpoint = false;
            StageStore.RestartEnemyIndex = 0;
            StartCoroutine(StageIntroRoutine());
        }

        IEnumerator StageIntroRoutine()
        {
            SetupEnemy(_enemyIndex);

            player.PlayEntry();
            enemy.PlayEntry();

            yield return new WaitForSeconds(entryWaitSec);

            enemy.GetComponent<EnemyStage1Driver>()?.PlayAttackLoop();

            _phase = Phase.Battle;
        }

        void SetupEnemy(int index)
        {
            SetEnemyAnimationPaused(false);

            if (gaugeService != null) gaugeService.CancelAll();
            CancelActiveGauge();

            if (stage == null || stage.enemyOrder == null || stage.enemyOrder.Length == 0)
            {
                End(false);
                return;
            }

            if (stage.playMode == PlayMode.Endless)
            {
                int randomIndex = Random.Range(0, stage.enemyOrder.Length);

                if (stage.enemyOrder.Length > 1 && randomIndex == _lastRandomEnemyIndex)
                    randomIndex = (randomIndex + 1) % stage.enemyOrder.Length;

                _lastRandomEnemyIndex = randomIndex;
                _currentEnemyCfg = stage.enemyOrder[randomIndex];
            }
            else
            {
                index = Mathf.Clamp(index, 0, stage.enemyOrder.Length - 1);
                _currentEnemyCfg = stage.enemyOrder[index];
            }

            if (_currentEnemyCfg == null)
            {
                End(false);
                return;
            }

            enemy.SetupNoStart(_currentEnemyCfg, player, null, null);

            _pendingTimeoutDamage = false;
            _hitEventPassedThisCycle = false;

ui.Refresh(stage, player, enemy, _timeLeft);

if (stage.playMode == PlayMode.Endless)
    ui.SetStageNumber(_enemyIndex + 1, -1);
else
    ui.SetStageNumber(_enemyIndex + 1, stage.enemyOrder.Length);

enemy.ApplyVisual(_currentEnemyCfg);

            UpdatePinchUI();
        }

        void Update()
        {
            if (_ended) return;
            if (_phase != Phase.Battle) return;

            _timeLeft -= Time.deltaTime;

            if (_timeLeft <= 0f)
            {
                _timeLeft = 0f;
                End(false);
                return;
            }

            if (player.IsDead())
            {
                StartCoroutine(GameOverSequence());
                return;
            }

            ui.Refresh(stage, player, enemy, _timeLeft);
            UpdatePinchUI();
            UpdateKuzuMusouButton();
        }

        public void RequestGaugeFromAnim(float durationOverride = -1f, EnemyStage1Driver driver = null)
        {
            if (_musouRunning) return;
            if (_ended) return;
            if (_phase != Phase.Battle) return;
            if (_activeGauge != null) return;
            if (_currentEnemyCfg == null) return;

            if (!_musouConsumed && ui != null && ui.Kuzu != null && ui.Kuzu.CanMusou())
            {
                StartCoroutine(KuzuMusouRoutine());
                return;
            }

            _pausedDriver = driver;

            _hitEventPassedThisCycle = false;
            _pendingTimeoutDamage = false;

            float from01 = 0.5f;
            float to01 = 0.8f;

            if (_currentEnemyCfg != null)
                _currentEnemyCfg.GetSuccessRange(out from01, out to01);

            float successWidth = Mathf.Abs(to01 - from01);
float graceWidth01 = successWidth * _currentEnemyCfg.gracePercent;

var req = new TimingGaugeRequest
{
    anchorType = GaugeAnchorType.FollowTransform,
    followTarget = playerGaugeAnchor != null ? playerGaugeAnchor : player.transform,
    worldOffset = Vector3.zero,
    durationSec = (durationOverride > 0.01f) ? durationOverride : _currentEnemyCfg.gaugeDurationSec,
    successFrom01 = from01,
    successTo01 = to01,
    graceWidth01 = graceWidth01,
    inputType = GaugeInputType.Tap,
};

            req.onSuccessWithQuality01 = (quality01) =>
            {
                if (_ended) return;
                _activeGauge = null;

                if (ui != null)
                    ui.SetPauseButtonInteractable(true);

                _pausedDriver = null;

                AddCombo();

                _pendingTimingPercent = Mathf.RoundToInt(
    Mathf.Lerp(minPercent, maxPercent, Mathf.Clamp01(quality01))
);

_pendingComboPercent = Mathf.Max(0, _combo - 1) * Mathf.RoundToInt(comboBonusPerStep * 100f);
_pendingPinchPercent = _pinch ? Mathf.RoundToInt(pinchBonus * 100f) : 0;

_pendingPerfect = _pendingTimingPercent >= perfectTimingThreshold;
_pendingPerfectPercent = _pendingPerfect ? perfectBonusPercent : 0;

// スコア用
_pendingTotalPercent = _pendingTimingPercent + _pendingComboPercent + _pendingPinchPercent + _pendingPerfectPercent;
_pendingAddP = Mathf.RoundToInt(_currentEnemyCfg.baseKuzuPoint * (_pendingTotalPercent / 100f));

// ゲージ用：タイミング + パーフェクトのみ
_pendingGaugePercent = _pendingTimingPercent + _pendingPerfectPercent;

ui.Kuzu.AddKuzu(_pendingAddP);
_pendingPointTarget = ui.Kuzu.KuzuPoint;
ui.Kuzu.AddGaugePercent(_pendingGaugePercent);

                UpdateKuzuMusouButton();
                StartCoroutine(SuccessFlow());
                SaveOniDefeatRecord(true, _pendingAddP, _pendingTotalPercent);
            };

            req.onGraceSuccessWithQuality01 = (quality01) =>
{
    if (_ended) return;
    _activeGauge = null;

    if (ui != null)
        ui.SetPauseButtonInteractable(true);

    _pausedDriver = null;

    AddCombo();

    _pendingTimingPercent = 125;
_pendingComboPercent = Mathf.Max(0, _combo - 1) * Mathf.RoundToInt(comboBonusPerStep * 100f);
_pendingPinchPercent = _pinch ? Mathf.RoundToInt(pinchBonus * 100f) : 0;

_pendingPerfect = false;
_pendingPerfectPercent = 0;

// スコア用
_pendingTotalPercent = _pendingTimingPercent + _pendingComboPercent + _pendingPinchPercent + _pendingPerfectPercent;
_pendingAddP = Mathf.RoundToInt(_currentEnemyCfg.baseKuzuPoint * (_pendingTotalPercent / 100f));

// ゲージ用：ギリは timingPercent をそのまま使う
_pendingGaugePercent = _pendingTimingPercent;

ui.Kuzu.AddKuzu(_pendingAddP);
ui.Kuzu.AddGaugePercent(_pendingGaugePercent);

_pendingPointTarget = ui.Kuzu.KuzuPoint;

    UpdateKuzuMusouButton();
    StartCoroutine(GraceSuccessFlow());
    SaveOniDefeatRecord(true, _pendingAddP, _pendingTotalPercent);
};

            req.onSuccess = () => { };

            req.onMiss = () =>
            {
                if (_ended) return;
                _activeGauge = null;

                if (ui != null)
                    ui.SetPauseButtonInteractable(true);

                _pausedDriver?.ResumeAttackAnimation();
                _pausedDriver = null;

                StartCoroutine(FailFlow());
            };

            req.onTimeout = () =>
            {
                if (_ended) return;

                CancelActiveGauge();
                _activeGauge = null;

                if (ui != null)
                    ui.SetPauseButtonInteractable(true);

                _pausedDriver?.ResumeAttackAnimation();
                _pausedDriver = null;

                if (_hitEventPassedThisCycle)
                {
                    ApplyTimeoutDamage();
                    return;
                }

                _pendingTimeoutDamage = true;
            };

            _activeGauge = gaugeService.Request(req);
            if (ui != null)
                ui.SetPauseButtonInteractable(false);
        }

        public void OnEnemyAttackHitFromAnim()
        {
            if (_ended) return;
            if (_phase != Phase.Battle) return;

            _hitEventPassedThisCycle = true;

            if (!_pendingTimeoutDamage) return;

            _pendingTimeoutDamage = false;
            ApplyTimeoutDamage();
        }

        void CancelActiveGauge()
        {
            if (_activeGauge != null)
            {
                _activeGauge.Cancel();
                _activeGauge = null;
            }

            if (_pausedDriver != null)
            {
                _pausedDriver.ResumeAttackAnimation();
                _pausedDriver = null;
            }

            if (ui != null)
                ui.SetPauseButtonInteractable(true);
        }

        IEnumerator SuccessFlow()
        {
            _phase = Phase.RunToNext;
            SetEnemyAnimationPaused(true);

            int vIndex = PickSuccessVariantIndex();

            Sprite cutin = successCutin;
            string cutinText = successCutinText;

            if (vIndex >= 0 && cutinTextImageUI != null)
            {
                var v = successVariants[vIndex];

                if (v.cutinTextImage != null)
                {
                    cutinTextImageUI.sprite = v.cutinTextImage;
                    cutinTextImageUI.gameObject.SetActive(true);
                }
                else
                {
                    cutinTextImageUI.gameObject.SetActive(false);
                }
            }

            if (useCutinOnSuccess && effect != null && cutin != null)
                yield return effect.PlayCutIn(cutin, cutinText);

            ui.ShowBigPercent(_pendingTotalPercent);
            ui.ShowBigKuzuP(_pendingAddP);
            ui.ShowBigTiming(_pendingTimingPercent);
            ui.ShowBigTimingImage(_pendingTimingPercent);
            ui.ShowBigCombo(_pendingComboPercent);

            if (_pendingPinchPercent > 0) ui.ShowBigPinch(_pendingPinchPercent);
            else ui.HideBigPinch();

            if (_pendingPerfect)
    ui.ShowBigPerfect(_pendingPerfectPercent);
else
    ui.HideBigPerfect();

            if (_pendingPointTarget >= 0)
                ui.AnimatePointIncrease(_pendingPointTarget);

            if (vIndex >= 0)
            {
                var v = successVariants[vIndex];
                player.PlayAttack(v.playerAttackState);
            }
            else
            {
                player.PlayAttack();
            }

            enemy.PlayDeath();

            yield return new WaitForSeconds(0.6f);
            yield return StartCoroutine(ui.PlayRunToNext());

            _enemyIndex++;

            if (stage.playMode != PlayMode.Endless)
            {
                if (_enemyIndex >= stage.enemyOrder.Length)
                {
                    End(true);
                    yield break;
                }
            }

            ui.HideAllBigTexts();
            SetupEnemy(_enemyIndex);

            enemy.PlayEntry();
            yield return new WaitForSeconds(entryWaitSec);

            enemy.GetComponent<EnemyStage1Driver>()?.PlayAttackLoop();

            _phase = Phase.Battle;
        }

        IEnumerator FailFlow()
        {
            _phase = Phase.GameOver;

            if (useCutinOnFail && effect != null && failCutin != null)
                yield return effect.PlayCutIn(failCutin, failCutinText);

            yield return StartCoroutine(GameOverSequence());
        }

        void ApplyTimeoutDamage()
        {
            if (_ended) return;
            if (_currentEnemyCfg == null) return;

            ResetCombo();
            StartCoroutine(TimeoutSequence());
        }

        void End(bool clear)
        {
            if (_ended) return;
            _ended = true;

            _phase = Phase.GameOver;

            CancelActiveGauge();
            _pendingTimeoutDamage = false;
            _hitEventPassedThisCycle = false;

            SaveResultAndLoad(clear, clear ? "Clear" : "TimeUp");
        }

        void ResetCombo()
        {
            _combo = 0;
            if (ui != null) ui.SetCombo(_combo);
        }

        void AddCombo()
        {
            _combo = Mathf.Clamp(_combo + 1, 0, comboMax);
            if (ui != null) ui.SetCombo(_combo);
        }

void UpdatePinchUI()
{
    if (player == null || ui == null) return;

    bool pinchNow = player.Hp <= 1;

    if (_pinch != pinchNow)
    {
        _pinch = pinchNow;
        ui.SetPinch(_pinch);
    }
}

        int PickSuccessVariantIndex()
        {
            if (successVariants == null || successVariants.Length == 0)
                return -1;

            if (successVariants.Length == 1)
                return 0;

            int idx = Random.Range(0, successVariants.Length);
            if (idx == _lastSuccessVariantIndex)
                idx = (idx + 1) % successVariants.Length;

            _lastSuccessVariantIndex = idx;
            return idx;
        }

        void SaveResultAndLoad(bool cleared, string reason)
        {
            int kuzuPoint = (ui != null && ui.Kuzu != null) ? ui.Kuzu.KuzuPoint : 0;

            int defeated = _enemyIndex;
            if (cleared && stage != null && stage.enemyOrder != null)
                defeated = stage.enemyOrder.Length;

            int restartIndex = 0;
            if (!cleared)
            {
                restartIndex = Mathf.Clamp(_enemyIndex, 0, stage.enemyOrder.Length - 1);
            }

            var r = new ResultData
            {
                cleared = cleared,
                reason = reason,
                stageId = 0,
                kuzuPoint = kuzuPoint,
                bonusCount = 0,
                mode = playMode,
                defeatedOniCount = defeated,
                restartEnemyIndex = restartIndex,
                currentGaugePercent = (ui != null && ui.Kuzu != null) ? ui.Kuzu.GaugePercent : 0,
                currentCombo = _combo,
            };

            ResultData.Last = r;

SaveBest(mode: r.mode, score: r.kuzuPoint, defeat: r.defeatedOniCount);

if (r.mode == PlayMode.Short && cleared)
{
    PlayerPrefs.SetInt("Unlocked_Long", 1);

    // Short 初回クリア後にレビュー要求を予約
    if (PlayerPrefs.GetInt("REVIEW_REQUEST_SHORT_CLEAR_DONE", 0) == 0)
    {
        PlayerPrefs.SetInt("REQUEST_REVIEW_ON_STAGESELECT", 1);
        PlayerPrefs.SetInt("REVIEW_REQUEST_SHORT_CLEAR_DONE", 1);
    }
}

if (r.mode == PlayMode.Long)
{
    int bestDefeat = PlayerPrefs.GetInt($"BestDefeatedOni_{PlayMode.Long}", 0);

    if (bestDefeat >= 30 || r.defeatedOniCount >= 30)
    {
        PlayerPrefs.SetInt("Unlocked_Endless", 1);
    }
}

PlayerPrefs.Save();

            SceneFlow.LoadResult();
        }

        static string BestScoreKey(PlayMode m) => $"BestKuzuPoint_{m}";
        static string BestDefeatKey(PlayMode m) => $"BestDefeatedOni_{m}";

        static void SaveBest(PlayMode mode, int score, int defeat)
        {
            int bestScore = PlayerPrefs.GetInt(BestScoreKey(mode), 0);
            if (score > bestScore) PlayerPrefs.SetInt(BestScoreKey(mode), score);

            int bestDefeat = PlayerPrefs.GetInt(BestDefeatKey(mode), 0);
            if (defeat > bestDefeat) PlayerPrefs.SetInt(BestDefeatKey(mode), defeat);

            PlayerPrefs.Save();
        }

        public void SetPausedDriver(EnemyStage1Driver driver)
        {
            _pausedDriver = driver;
        }

        public void OnPressKuzuMusouButton()
        {
            if (_ended) return;
            if (_musouRunning) return;
            if (_musouConsumed) return;
            if (ui == null || ui.Kuzu == null) return;
            if (!ui.Kuzu.CanMusou()) return;

            _musouReady = true;
            ui.ShowKuzuGaugeMaxButton(false);
        }

        void UpdateKuzuMusouButton()
        {
            if (ui == null || ui.Kuzu == null) return;

            bool show =
                !_ended &&
                !_musouRunning &&
                !_musouConsumed &&
                ui.Kuzu.CanMusou();

            ui.ShowKuzuGaugeMaxButton(show);
        }

        void SetEnemyAnimationPaused(bool paused)
        {
            if (enemy == null) return;

            var anim = enemy.GetComponent<Animator>();
            if (anim == null) return;

            anim.speed = paused ? 0f : 1f;
        }

        Transform GetMusouAnchor(int step)
        {
            switch (step)
            {
                case 0: return musouLeftAnchor != null ? musouLeftAnchor : playerGaugeAnchor;
                case 1: return musouRightAnchor != null ? musouRightAnchor : playerGaugeAnchor;
                case 2: return musouLeftAnchor != null ? musouLeftAnchor : playerGaugeAnchor;
                case 3: return musouRightAnchor != null ? musouRightAnchor : playerGaugeAnchor;
                default: return musouCenterAnchor != null ? musouCenterAnchor : playerGaugeAnchor;
            }
        }

        IEnumerator TimeoutSequence()
        {
            _phase = Phase.GameOver;

            int dmg = _currentEnemyCfg.damageToPlayer;

            bool ended = false;
            void OnEnd() => ended = true;

            ui.HideDamageIcon();

            player.OnTimeoutAnimEnd -= OnEnd;
            player.OnTimeoutAnimEnd += OnEnd;

            ui.ShowDamageIcon(dmg);
            player.PlayTimeout();

            yield return new WaitForSeconds(0.15f);
            player.TakeDamage(dmg);

            yield return new WaitUntil(() => ended);

            player.OnTimeoutAnimEnd -= OnEnd;
            ui.HideDamageIcon();

            ui.Refresh(stage, player, enemy, _timeLeft);

            if (player.IsDead())
            {
                StartCoroutine(GameOverSequence());
                yield break;
            }

            player.PlayIdle();
            _phase = Phase.Battle;
        }

        IEnumerator GameOverSequence()
        {
            _phase = Phase.GameOver;

            CancelActiveGauge();

            player.PlayDamage();
            enemy.PlayVictory();

            yield return new WaitForSeconds(0.8f);

            SaveResultAndLoad(false, "GameOver");
        }

        IEnumerator KuzuMusouRoutine()
        {
            _musouReady = false;
            _musouRunning = true;
            _musouConsumed = true;

            _musouSuccessCount = 0;
            _musouTotalPercent = 0;
            _musouAddP = 0;
            _musouStepIndex = 0;

            CancelActiveGauge();
            ui.ShowKuzuGaugeMaxButton(false);
            SetEnemyAnimationPaused(true);

            ui.Kuzu.ResetGauge();
            ui.ForceRefreshKuzuGauge();
            UpdateKuzuMusouButton();
            yield return StartCoroutine(ui.PlayCutInKuzuMax());

            for (int i = 0; i < 5; i++)
            {
                _musouStepIndex = i;

                bool finished = false;
                bool success = false;
                int percent = 0;

                float from01 = 0.5f;
                float to01 = 0.8f;
                _currentEnemyCfg.GetSuccessRange(out from01, out to01);

                float width = to01 - from01;
                width -= musouRangeShrink * i;
                width = Mathf.Max(width, musouMinRange);

                float center = (from01 + to01) * 0.5f;
                from01 = center - width * 0.5f;
                to01 = center + width * 0.5f;

                float baseDuration = _currentEnemyCfg.gaugeDurationSec;
                float duration = baseDuration * (1f - musouSpeedUp * i);
                duration = Mathf.Max(duration, musouMinDuration);

                float successWidth = Mathf.Abs(to01 - from01);
float graceWidth01 = successWidth * _currentEnemyCfg.gracePercent;

var req = new TimingGaugeRequest
{
    anchorType = GaugeAnchorType.FollowTransform,
    followTarget = GetMusouAnchor(i),
    worldOffset = Vector3.zero,
    durationSec = duration,
    successFrom01 = from01,
    successTo01 = to01,
    graceWidth01 = graceWidth01,
    inputType = GaugeInputType.Tap,
};

                req.onSuccessWithQuality01 = (q) =>
                {
                    success = true;
                    percent = Mathf.RoundToInt(Mathf.Lerp(100f, 200f, Mathf.Clamp01(q)));
                    finished = true;
                };

                req.onGraceSuccessWithQuality01 = (q) =>
                {
                    success = true;
                    percent = 100;
                    finished = true;
                };

                req.onMiss = () =>
                {
                    success = false;
                    finished = true;
                };

                req.onTimeout = () =>
                {
                    success = false;
                    finished = true;
                };

                _activeGauge = gaugeService.Request(req);

                if (_activeGauge != null)
                    _activeGauge.BringToFront();

                yield return new WaitUntil(() => finished);

                CancelActiveGauge();
                Transform anchor = GetMusouAnchor(i);

                if (success)
                {
                    _musouSuccessCount++;

                    SoundManager.Instance?.PlaySE("Sword_Big");
                    yield return StartCoroutine(ui.ShowMusouJudge(true, anchor.position, Camera.main));
                }
                else
                {
                    SoundManager.Instance?.PlaySE("Musou_Fail");
                    yield return StartCoroutine(ui.ShowMusouJudge(false, anchor.position, Camera.main));
                }

                yield return null;
            }

            ui.ShowCutInKuzuMax(false);

            if (_musouSuccessCount <= 0)
            {
                ui.Kuzu.ResetGauge();
                ui.ForceRefreshKuzuGauge();
                SetEnemyAnimationPaused(false);

                StartCoroutine(GameOverSequence());
                yield break;
            }

            _musouAddP = _currentEnemyCfg.baseKuzuPoint * _musouSuccessCount;

int currentPoint = ui.Kuzu.KuzuPoint;
ui.Kuzu.AddRawKuzu(_musouAddP);
_pendingPointTarget = currentPoint + _musouAddP;

ui.Kuzu.ResetGauge();
ui.ForceRefreshKuzuGauge();
UpdateKuzuMusouButton();

int musouPercent = _musouSuccessCount * 100;
// ① 100% / 200% / 300% ...
ui.ShowBigPercent(musouPercent);
// ② 1回 / 2回 / 3回 ...
ui.ShowBigMusou(_musouSuccessCount);
// ③ +クズポイント
ui.ShowBigKuzuP(_musouAddP);

            if (_pendingPointTarget >= 0)
                ui.AnimatePointIncrease(_pendingPointTarget);

            SetEnemyAnimationPaused(false);
            SaveOniDefeatRecord(false, 0, 0);

            enemy.PlayDeath();

            yield return new WaitForSeconds(0.6f);
            yield return StartCoroutine(ui.PlayRunToNext());

            _musouRunning = false;

            _enemyIndex++;

            if (stage.playMode != PlayMode.Endless)
{
    if (_enemyIndex >= stage.enemyOrder.Length)
    {
        End(true);
        yield break;
    }
}

            _musouConsumed = false;

            ui.HideAllBigTexts();
            SetupEnemy(_enemyIndex);
            enemy.PlayEntry();
            yield return new WaitForSeconds(entryWaitSec);
            enemy.GetComponent<EnemyStage1Driver>()?.PlayAttackLoop();
            _phase = Phase.Battle;
        }

        IEnumerator GraceSuccessFlow()
        {
            Debug.Log("[Grace] Flow Start");

            _phase = Phase.RunToNext;
            SetEnemyAnimationPaused(true);
            Debug.Log("[Grace] Enemy Paused");

            bool cutinTriggered = false;
            bool hitTriggered = false;
            bool endTriggered = false;

            void OnCutIn()
            {
                cutinTriggered = true;
                Debug.Log("[Grace] OnGiriCutInEvent");
            }

            void OnHit()
            {
                hitTriggered = true;
                Debug.Log("[Grace] OnGiriHitEvent");
            }

            void OnEnd()
            {
                endTriggered = true;
                Debug.Log("[Grace] OnGiriEndEvent");
            }

            player.OnGiriCutInEvent += OnCutIn;
            player.OnGiriHitEvent += OnHit;
            player.OnGiriEndEvent += OnEnd;

            player.PlayAttack(graceAttackState);
            Debug.Log("[Grace] PlayAttack: " + graceAttackState);

            yield return new WaitUntil(() => cutinTriggered || _ended);
            Debug.Log("[Grace] Passed CutIn Wait. ended=" + _ended);

            if (!_ended && effect != null && graceCutin != null)
            {
                SetPlayerAnimationPaused(true);
                SetEnemyAnimationPaused(true);
                Debug.Log("[Grace] CutIn Start");

                if (graceCutinTextImageUI != null)
                {
                    if (graceCutinTextImage != null)
                    {
                        graceCutinTextImageUI.sprite = graceCutinTextImage;
                        graceCutinTextImageUI.gameObject.SetActive(true);
                    }
                    else
                    {
                        graceCutinTextImageUI.gameObject.SetActive(false);
                    }
                }

                yield return effect.PlayCutIn(graceCutin, graceCutinText);

                Debug.Log("[Grace] CutIn End");
                SetPlayerAnimationPaused(false);
            }

            if (_ended)
            {
                Debug.Log("[Grace] Flow ended before hit");

                SetPlayerAnimationPaused(false);
                SetEnemyAnimationPaused(false);

                player.OnGiriCutInEvent -= OnCutIn;
                player.OnGiriHitEvent -= OnHit;
                player.OnGiriEndEvent -= OnEnd;
                yield break;
            }

            ui.ShowBigPercent(_pendingTotalPercent);
            ui.ShowBigKuzuP(_pendingAddP);
            ui.ShowBigTiming(_pendingTimingPercent);
            ui.ShowBigTimingImageGrace();
            ui.ShowBigCombo(_pendingComboPercent);

            if (_pendingPinchPercent > 0) ui.ShowBigPinch(_pendingPinchPercent);
            else ui.HideBigPinch();
            ui.ShowBigGiri();

if (_pendingPerfect)
    ui.ShowBigPerfect(_pendingPerfectPercent);
else
    ui.HideBigPerfect();

            if (_pendingPointTarget >= 0)
                ui.AnimatePointIncrease(_pendingPointTarget);

            Debug.Log("[Grace] Waiting Hit Event");

            yield return new WaitUntil(() => hitTriggered || _ended);
            Debug.Log("[Grace] Passed Hit Wait. hitTriggered=" + hitTriggered + " ended=" + _ended);

            if (!_ended)
            {
                Debug.Log("[Grace] Play Death");

                enemy.StopLoop();
                SetEnemyAnimationPaused(false);
                enemy.PlayDeath();
            }

            yield return new WaitUntil(() => endTriggered || _ended);
            Debug.Log("[Grace] Passed End Wait. endTriggered=" + endTriggered + " ended=" + _ended);

            player.OnGiriCutInEvent -= OnCutIn;
            player.OnGiriHitEvent -= OnHit;
            player.OnGiriEndEvent -= OnEnd;

            if (_ended) yield break;

            yield return new WaitForSeconds(0.2f);
            yield return StartCoroutine(ui.PlayRunToNext());

            _enemyIndex++;

            if (stage.playMode != PlayMode.Endless)
            {
                if (_enemyIndex >= stage.enemyOrder.Length)
                {
                    End(true);
                    yield break;
                }
            }

            ui.HideBigGiri();
            ui.HideAllBigTexts();
            SetupEnemy(_enemyIndex);

            enemy.PlayEntry();
            yield return new WaitForSeconds(entryWaitSec);
            enemy.GetComponent<EnemyStage1Driver>()?.PlayAttackLoop();

            _phase = Phase.Battle;
        }

        void SetPlayerAnimationPaused(bool paused)
        {
            if (player == null) return;

            var anim = player.GetComponent<Animator>();
            if (anim == null) return;

            anim.speed = paused ? 0f : 1f;
        }

        void SaveOniDefeatRecord(bool countScore, int score, int percent)
        {
            if (_currentEnemyCfg == null) return;

            int enemyId = _currentEnemyCfg.enemyId;
            OniRecordManager.MarkDiscovered(enemyId);

            if (countScore)
                OniRecordManager.AddDefeat(enemyId, score, percent);
            else
                OniRecordManager.AddDefeat(enemyId, 0, 0);
        }

        

    }
}