using System.Collections.Generic;
using ArmyClash.Config.TypesData;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace ArmyClash.Config
{
    [CreateAssetMenu(fileName = "BattleConfig", menuName = "ArmyClash/Battle Config")]
    public class BattleConfig : SerializedScriptableObject
    {
        [field: Header("Army Settings")]
        [field: SerializeField] public int UnitsPerTeam { get; private set; } = 20;
        [field: SerializeField] public int RandomSeed { get; private set; } = 12345;
        [field: SerializeField] public float StoppingDistance { get; private set; } = 1.5f;

        [field: Header("Spawn Settings")]
        [field: SerializeField] public float SpawnLineSpacing { get; private set; } = 15f;
        [field: SerializeField] public float UnitSpacing { get; private set; } = 2f;

        [field: Header("Stats")]
        [field: SerializeField] public UnitBaseStatsConfig BaseStats { get; private set; }
        
        [field: Header("Visual")]
        [field: SerializeField] public UnitVisualConfig VisualConfig { get; private set; }

        [Header("Shape Modifiers")] 
        [OdinSerialize] private Dictionary<ShapeType, UnitModifierConfig> _shapeModifiers =
            new Dictionary<ShapeType, UnitModifierConfig>();

        [Header("Size Modifiers")]
        [OdinSerialize] private Dictionary<SizeType, UnitModifierConfig> _sizeModifiers =
            new Dictionary<SizeType, UnitModifierConfig>();

        [Header("Color Modifiers")]
        [OdinSerialize] private Dictionary<ColorType, UnitModifierConfig> _colorModifiers =
            new Dictionary<ColorType, UnitModifierConfig>();

        public UnitModifierConfig GetShapeModifier(ShapeType shape) => _shapeModifiers[shape];

        public UnitModifierConfig GetSizeModifier(SizeType size) => _sizeModifiers[size];

        public UnitModifierConfig GetColorModifier(ColorType color) => _colorModifiers[color];
    }
}
