using UnityEngine;

namespace ArmyClash.Config
{
    [CreateAssetMenu(fileName = "UnitModifier", menuName = "ArmyClash/Unit Modifier")]
    public class UnitModifierConfig : ScriptableObject
    {
        public float HpModifier;
        public float AtkModifier;
        public float SpeedModifier;
        public float AtkSpdModifier;
    }
}
