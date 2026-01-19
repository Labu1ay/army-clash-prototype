using Scellecs.Morpeh;
using UnityEngine;
using ArmyClash.ECS.Components;

namespace ArmyClash.ECS.Systems
{
  public class MoveToTargetSystem : ISystem
  {
    private Filter _unitsFilter;
    private Filter _battleStateFilter;

    public World World { get; set; }

    public void OnAwake()
    {
      _unitsFilter = World.Filter.With<UnitTag>()
        .With<TargetComponent>()
        .With<TransformRefComponent>()
        .With<StatsComponent>()
        .With<MoveComponent>()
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
        ref var target = ref entity.GetComponent<TargetComponent>();
        if (target.Target.IsNullOrDisposed() || target.Target.Has<DeadTag>())
          continue;

        ref var transformRef = ref entity.GetComponent<TransformRefComponent>();
        ref var stats = ref entity.GetComponent<StatsComponent>();
        ref var move = ref entity.GetComponent<MoveComponent>();

        var targetTransform = target.Target.GetComponent<TransformRefComponent>().Transform;
        Vector3 direction = targetTransform.position - transformRef.Transform.position;
        float distance = direction.magnitude;

        if (distance > move.StoppingDistance)
        {
          direction.Normalize();
          transformRef.Transform.position += direction * stats.Speed * deltaTime;
          transformRef.Transform.rotation = Quaternion.LookRotation(direction);
        }
      }
    }

    public void Dispose()
    {
    }
  }
}