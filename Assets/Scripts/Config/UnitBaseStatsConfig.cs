using UnityEngine;

namespace ArmyClash.Config
{
    [CreateAssetMenu(fileName = "UnitBaseStats", menuName = "ArmyClash/Unit Base Stats")]
    public class UnitBaseStatsConfig : ScriptableObject
    {
        public float BaseHp = 100f;
        public float BaseAtk = 10f;
        public float BaseSpeed = 10f;
        public float BaseAtkSpd = 1f;
    }
}
