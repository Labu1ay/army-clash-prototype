using Scellecs.Morpeh;
using UnityEngine;
using ArmyClash.ECS.Components;

namespace ArmyClash.ECS.Systems
{
  public class TargetAcquireSystem : ISystem
  {
    private Filter _unitsFilter;
    private Filter _battleStateFilter;

    public World World { get; set; }

    public void OnAwake()
    {
      _unitsFilter = World.Filter.With<UnitTag>()
        .With<TeamComponent>()
        .With<TargetComponent>()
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
        ref var target = ref entity.GetComponent<TargetComponent>();
        ref var team = ref entity.GetComponent<TeamComponent>();
        ref var transformRef = ref entity.GetComponent<TransformRefComponent>();

        if (!target.Target.IsNullOrDisposed() && !target.Target.Has<DeadTag>())
          continue;

        target.Target = FindClosestEnemy(entity, team.TeamId, transformRef.Transform.position);
      }
    }

    private Entity FindClosestEnemy(Entity self, int teamId, Vector3 position)
    {
      Entity closest = default;
      float closestDistance = float.MaxValue;

      foreach (var other in _unitsFilter)
      {
        if (other == self)
          continue;

        ref var otherTeam = ref other.GetComponent<TeamComponent>();
        if (otherTeam.TeamId == teamId)
          continue;

        ref var otherTransform = ref other.GetComponent<TransformRefComponent>();
        float distance = Vector3.Distance(position, otherTransform.Transform.position);

        if (distance < closestDistance)
        {
          closestDistance = distance;
          closest = other;
        }
      }

      return closest;
    }

    public void Dispose()
    {
    }
  }
}