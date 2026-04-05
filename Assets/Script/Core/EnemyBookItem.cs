// Assets/Script/Data/EnemyBookItem.cs
using UnityEngine;

namespace KuzuSamurai.Data
{
    [CreateAssetMenu(menuName = "KuzuSamurai/EnemyBookItem")]
    public class EnemyBookItem : ScriptableObject
    {
        public EnemyConfig enemyConfig;
        public string displayName;
        public Sprite icon;
    }
}