using Scellecs.Morpeh;
using UnityEngine;
using ArmyClash.ECS.Components;

namespace ArmyClash.ECS.Systems
{
  public class AttackSystem : ISystem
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
        .With<AttackCooldownComponent>()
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
        ref var cooldown = ref entity.GetComponent<AttackCooldownComponent>();

        var targetTransform = target.Target.GetComponent<TransformRefComponent>().Transform;
        float distance = Vector3.Distance(transformRef.Transform.position, targetTransform.position);

        if (distance <= move.StoppingDistance && cooldown.TimeLeft <= 0f)
        {
          ref var targetStats = ref target.Target.GetComponent<StatsComponent>();
          targetStats.Hp -= stats.Atk;
          cooldown.TimeLeft = stats.AtkSpd;
        }
      }
    }

    public void Dispose()
    {
    }
  }
}