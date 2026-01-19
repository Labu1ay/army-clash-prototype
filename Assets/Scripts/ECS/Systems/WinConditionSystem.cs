using ArmyClash.Core.Services.SceneLoader;
using Scellecs.Morpeh;
using ArmyClash.ECS.Components;

namespace ArmyClash.ECS.Systems
{
  public class WinConditionSystem : ISystem
  {
    private readonly ISceneLoaderService _sceneLoaderService;

    private Filter _unitsFilter;
    private Filter _battleStateFilter;

    public WinConditionSystem(ISceneLoaderService sceneLoaderService)
    {
      _sceneLoaderService = sceneLoaderService;
    }

    public World World { get; set; }

    public void OnAwake()
    {
      _unitsFilter = World.Filter.With<UnitTag>()
        .With<TeamComponent>()
        .Without<DeadTag>()
        .Build();

      _battleStateFilter = World.Filter.With<BattleStateComponent>().Build();
    }

    public void OnUpdate(float deltaTime)
    {
      if (_battleStateFilter.IsEmpty())
        return;

      var battleEntity = _battleStateFilter.First();
      ref var battleState = ref battleEntity.GetComponent<BattleStateComponent>();

      if (!battleState.IsRunning)
        return;

      int team0Alive = 0;
      int team1Alive = 0;

      foreach (var entity in _unitsFilter)
      {
        ref var team = ref entity.GetComponent<TeamComponent>();
        if (team.TeamId == 0)
          team0Alive++;
        else if (team.TeamId == 1)
          team1Alive++;
      }

      if (team0Alive == 0 || team1Alive == 0)
      {
        battleState.IsRunning = false;
        battleState.WinnerTeamId = team0Alive > 0 ? 0 : 1;
        _sceneLoaderService.Load(Constants.MENU_SCENE_NAME, delayBeforeLoad: 1f);
      }
    }

    public void Dispose()
    {
    }
  }
}