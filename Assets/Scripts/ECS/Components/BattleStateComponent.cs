using Scellecs.Morpeh;

namespace ArmyClash.ECS.Components
{
  public struct BattleStateComponent : IComponent
  {
    public bool IsRunning;
    public int WinnerTeamId;
  }
}