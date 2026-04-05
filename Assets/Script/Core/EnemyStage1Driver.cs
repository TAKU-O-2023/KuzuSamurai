using UnityEngine;

namespace KuzuSamurai.Combat
{
    public class EnemyStage1Driver : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] Animator animator;
        [SerializeField] StageManager stageManager;

        [Header("Animator State Names")]
        [SerializeField] string attackLoopStateName = "Oni_AttackLoop_Stage1";

        void Reset()
        {
            animator = GetComponent<Animator>();
        }

        void Awake()
        {
            if (animator == null) animator = GetComponent<Animator>();
        }

        // ★Start では再生しない（Entry後に呼ぶ）
        void Start() { }

        // ★Entry後に必ずこれを呼ぶ
        public void PlayAttackLoop()
        {
            if (animator == null) return;
            if (string.IsNullOrEmpty(attackLoopStateName)) return;
                        animator.speed = 1f;
            animator.Play(attackLoopStateName, 0, 0f);
        }

public void Anim_StartGauge(AnimationEvent e)
{
    if (stageManager == null) return;

    // AnimationEvent float が入っている時だけ override
    if (e != null && e.floatParameter > 0.01f)
    {
        stageManager.RequestGaugeFromAnim(e.floatParameter);
        return;
    }

    // override なしで EnemyConfig.gaugeDurationSec を使う
    stageManager.RequestGaugeFromAnim(-1f);
}
/*
        // AnimationEvent: ゲージ開始フレーム
        public void Anim_StartGauge(AnimationEvent e)
        {
            if (stageManager == null) return;

            float dur = gaugeDuration;
            if (e != null && e.floatParameter > 0.01f) dur = e.floatParameter;

            stageManager.RequestGaugeFromAnim(dur);
        }
        */

        // ② 少し進んだ後にここで停止
        public void Anim_StartGaugeAndPause()
        {
            if (stageManager == null) return;

            stageManager.SetPausedDriver(this);

            if (animator != null)
                animator.speed = 0f;
        }

        // ③ ゲージ終了後に再開
        public void ResumeAttackAnimation()
        {
            if (animator != null)
                animator.speed = 1f;
        }

        // AnimationEvent: 斬撃ヒットフレーム
        public void Anim_AttackHit()
        {
            if (stageManager == null) return;
            stageManager.OnEnemyAttackHitFromAnim();
        }

        // AnimationEvent: ループ終端フレーム
        public void Anim_LoopEnd()
        {
            PlayAttackLoop();
        }
    }
}