using System.Collections.Generic;
using ArmyClash.Config.TypesData;
using Sirenix.OdinInspector;
using Sirenix.Serialization;
using UnityEngine;

namespace ArmyClash.Config
{
    [CreateAssetMenu(fileName = "UnitVisualConfig", menuName = "ArmyClash/Unit Visual Config")]
    public class UnitVisualConfig : SerializedScriptableObject
    {
        [OdinSerialize] private Dictionary<ShapeType, PrimitiveType> _shapes = new Dictionary<ShapeType, PrimitiveType>();
        [OdinSerialize] private Dictionary<SizeType, float> _sizes = new Dictionary<SizeType, float>();
        [OdinSerialize] private Dictionary<ColorType, Color> _colors = new Dictionary<ColorType, Color>();

        public PrimitiveType GetPrimitiveType(ShapeType shapeType) => _shapes[shapeType];

        public float GetScale(SizeType sizeType) => _sizes[sizeType];

        public Color GetColor(ColorType colorType) => _colors[colorType];
    }
}
