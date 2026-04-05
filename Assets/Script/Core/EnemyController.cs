using System.Collections;
using UnityEngine;
using KuzuSamurai.Data;

namespace KuzuSamurai.Combat
{
    public enum EnemyType
    {
        SmallOni,
        RushOni,
        SlowOni
    }

    public class EnemyController : MonoBehaviour
    {
        public int Hp { get; private set; }
        public int MaxHp { get; private set; }

        public EnemyType enemyType = EnemyType.SmallOni;

        [Header("Visual")]
        [SerializeField] GameObject visualRoot;     // ここだけ非表示にする
        [SerializeField] Animator enemyAnimator;
        [SerializeField] string entryStateName = "Oni_Entry";
[SerializeField] string victoryState = "Oni_Victory";

        EnemyConfig _cfg;
        PlayerController _player;
        System.Action _onWindup;
        System.Action _onAttackHit;

        Coroutine _loop;
[SerializeField] string deathState = "Oni_Death";

        void Awake()
        {
            if (visualRoot == null) visualRoot = gameObject;
        }

        public void Setup(EnemyConfig cfg, PlayerController player, System.Action onWindup, System.Action onAttackHit)
        {
            SetupInternal(cfg, player, onWindup, onAttackHit);
            StartLoop();
        }

        // 登場演出用 ループ開始しない
        public void SetupNoStart(EnemyConfig cfg, PlayerController player, System.Action onWindup, System.Action onAttackHit)
        {
            SetupInternal(cfg, player, onWindup, onAttackHit);
            StopLoop();
        }

        void SetupInternal(EnemyConfig cfg, PlayerController player, System.Action onWindup, System.Action onAttackHit)
        {
            _cfg = cfg;
            _player = player;
            _onWindup = onWindup;
            _onAttackHit = onAttackHit;

            MaxHp = Mathf.Max(1, cfg.maxHp);
            Hp = MaxHp;
        }

        public void StartLoop()
        {
            StopLoop();
            if (_cfg == null || _player == null) return;
            _loop = StartCoroutine(Loop());
        }

        public void StopLoop()
        {
            if (_loop != null)
            {
                StopCoroutine(_loop);
                _loop = null;
            }
        }

        public void Show(bool show)
        {
            if (visualRoot != null) visualRoot.SetActive(show);
        }

        public void PlayEntry()
        {
            if (enemyAnimator == null) return;
            if (string.IsNullOrEmpty(entryStateName)) return;
            enemyAnimator.Play(entryStateName, 0, 0f);
        }

        IEnumerator Loop()
        {
            while (Hp > 0 && _player != null && !_player.IsDead())
            {
                yield return new WaitForSeconds(_cfg.recoverSec);
                if (Hp <= 0 || _player == null || _player.IsDead()) yield break;

                _onWindup?.Invoke();
                yield return new WaitForSeconds(_cfg.windupSec);
                if (Hp <= 0 || _player == null || _player.IsDead()) yield break;

                _onAttackHit?.Invoke();
                yield return new WaitForSeconds(_cfg.attackSec);
            }

            _loop = null;
        }

        public void TakeDamage(int dmg)
        {
            Hp = Mathf.Max(0, Hp - Mathf.Max(0, dmg));
        }

        public bool IsDead()
        {
            return Hp <= 0;
        }

        public void PlayDeath()
{
    if (enemyAnimator == null) return;

    enemyAnimator.speed = 1f;
    enemyAnimator.Play(deathState, 0, 0f);
    enemyAnimator.Update(0f);

    Debug.Log($"[Enemy] PlayDeath state={deathState} current={enemyAnimator.GetCurrentAnimatorStateInfo(0).shortNameHash}");
}
public void PlayVictory()
{
    if (enemyAnimator == null) return;

    enemyAnimator.speed = 1f;
    enemyAnimator.Play(victoryState, 0, 0f);
    enemyAnimator.Update(0f);
}

public void ApplyVisual(EnemyConfig cfg)
{
    if (enemyAnimator != null && cfg.animatorOverride != null)
        enemyAnimator.runtimeAnimatorController = cfg.animatorOverride;
}

    }
}