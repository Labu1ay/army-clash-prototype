using ArmyClash.Config;
using ArmyClash.ECS.Components;

namespace ArmyClash.Utils
{
  public static class StatsCalculator
  {
    public static StatsComponent Calculate(
      UnitBaseStatsConfig baseStats,
      UnitModifierConfig shapeModifier,
      UnitModifierConfig sizeModifier,
      UnitModifierConfig colorModifier)
    {
      float hp = baseStats.BaseHp + shapeModifier.HpModifier + sizeModifier.HpModifier + colorModifier.HpModifier;
      float atk = baseStats.BaseAtk + shapeModifier.AtkModifier + sizeModifier.AtkModifier + colorModifier.AtkModifier;
      float speed = baseStats.BaseSpeed + shapeModifier.SpeedModifier + sizeModifier.SpeedModifier + colorModifier.SpeedModifier;
      float atkSpd = baseStats.BaseAtkSpd + shapeModifier.AtkSpdModifier + sizeModifier.AtkSpdModifier + colorModifier.AtkSpdModifier;

      return new StatsComponent
      {
        MaxHp = hp,
        Hp = hp,
        Atk = atk,
        Speed = speed,
        AtkSpd = atkSpd
      };
    }
  }
}