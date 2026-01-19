using Scellecs.Morpeh;
using ArmyClash.ECS.Components;

namespace ArmyClash.ECS.Systems
{
  public class CooldownTickSystem : ISystem
  {
    private Filter _cooldownFilter;
    private Filter _battleStateFilter;

    public World World { get; set; }

    public void OnAwake()
    {
      _cooldownFilter = World.Filter.With<AttackCooldownComponent>().Without<DeadTag>().Build();
      _battleStateFilter = World.Filter.With<BattleStateComponent>().Build();
    }

    public void OnUpdate(float deltaTime)
    {
      if (_battleStateFilter.IsEmpty())
        return;

      var battleState = _battleStateFilter.First().GetComponent<BattleStateComponent>();
      if (!battleState.IsRunning)
        return;

      foreach (var entity in _cooldownFilter)
      {
        ref var cooldown = ref entity.GetComponent<AttackCooldownComponent>();
        cooldown.TimeLeft -= deltaTime;
        if (cooldown.TimeLeft < 0f)
          cooldown.TimeLeft = 0f;
      }
    }

    public void Dispose()
    {
    }
  }
}