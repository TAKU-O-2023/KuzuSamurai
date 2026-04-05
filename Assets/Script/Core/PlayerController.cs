using UnityEngine;
using KuzuSamurai.Audio;
using System;

namespace KuzuSamurai.Combat
{
    public class PlayerController : MonoBehaviour
    {
        public int Hp { get; private set; }
        public int MaxHp { get; private set; }

        [SerializeField] Animator animator;

        [Header("State Names")]
        [SerializeField] string idleState = "Samurai_Idle";
        [SerializeField] string runState = "Samurai_Run";
        [SerializeField] string entryState = "Samurai_Entry";
        [SerializeField] string attackState = "Samurai_Attack";
        [SerializeField] string damageState = "Samurai_Damage";
        [SerializeField] string timeoutState = "Samurai_Timeout";

public event System.Action OnTimeoutAnimEnd;
public void Anim_TimeoutEnd() => OnTimeoutAnimEnd?.Invoke();

public event Action OnGiriCutInEvent;
        public event Action OnGiriHitEvent;
        public event Action OnGiriEndEvent;
        
        public void Setup(int maxHp)
        {
            MaxHp = Mathf.Max(1, maxHp);
            Hp = MaxHp;
        }

        public void TakeDamage(int dmg)
        {
            Hp = Mathf.Max(0, Hp - Mathf.Max(0, dmg));
        }

        public bool IsDead()
        {
            return Hp <= 0;
        }

        public void PlayRun()
        {
            if (animator) animator.Play(runState, 0, 0f);
        }

        public void PlayIdle()
        {
            if (animator) animator.Play(idleState, 0, 0f);
        }

        public void PlayEntry()
        {
            if (animator) animator.Play(entryState, 0, 0f);
        }

        public void PlayAttack()
        {
            if (animator) animator.Play(attackState, 0, 0f);
        }

        public void PlayDamage()
        {
            if (animator) animator.Play(damageState, 0, 0f);
        }

        public void PlayTimeout()
        {
            if (animator) animator.Play(timeoutState, 0, 0f);
        }

        // AnimationEventから呼ぶ
        public void Anim_PlaySlashSE()
        {
            if (SoundManager.Instance == null) return;
            SoundManager.Instance.PlaySE("Sword_Big"); // ここはAudioClip名に合わせる
        }
        // AnimationEventから呼ぶ
        public void Anim_PlayLoseSE()
        {
            if (SoundManager.Instance == null) return;
            SoundManager.Instance.PlaySE("LoseVoice"); // ここはAudioClip名に合わせる
        }
        public void PlayAttack(string attackStateName)
{
    if (animator == null) return;
    if (string.IsNullOrEmpty(attackStateName))
    {
        animator.Play(attackState, 0, 0f);
        return;
    }
    animator.Play(attackStateName, 0, 0f);
}

// AnimationEvent 用
        public void Anim_GiriCutIn()
        {
            OnGiriCutInEvent?.Invoke();
        }

        public void Anim_GiriHit()
        {
            OnGiriHitEvent?.Invoke();
        }

        public void Anim_GiriEnd()
        {
            OnGiriEndEvent?.Invoke();
        }

    }
}