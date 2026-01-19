using Scellecs.Morpeh;
using UnityEngine;
using ArmyClash.ECS.Components;

namespace ArmyClash.ECS.Systems
{
  public class DeathSystem : ISystem
  {
    private Filter _unitsFilter;
    private Filter _battleStateFilter;

    public World World { get; set; }

    public void OnAwake()
    {
      _unitsFilter = World.Filter.With<UnitTag>()
        .With<StatsComponent>()
        .With<TransformRefComponent>()
        .Without<DeadTag>()
        .Build();

      _battleStateFilter = World.Filter.With<BattleStateComponent>().Build();
    }

    public void OnUpdate(float deltaTime)
    {
      if (_battleStateFilter.IsEmpty())
        return;

      var battleState = _battleStateFilter.First().GetComponent<BattleStateComponent>();
      if (!battleState.IsRunning)
        return;

      foreach (var entity in _unitsFilter)
      {
        ref var stats = ref entity.GetComponent<StatsComponent>();

        if (stats.Hp <= 0f)
        {
          entity.AddComponent<DeadTag>();

          ref var transformRef = ref entity.GetComponent<TransformRefComponent>();
          if (transformRef.Transform != null)
          {
            Object.Destroy(transformRef.Transform.gameObject);
            transformRef.Transform = null;
          }
        }
      }
    }

    public void Dispose()
    {
    }
  }
}