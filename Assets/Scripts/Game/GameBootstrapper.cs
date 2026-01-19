using System;
using ArmyClash.ECS.Components;
using ArmyClash.ECS.Systems;
using ArmyClash.Game.Services.Systems;
using Scellecs.Morpeh;
using UniRx;
using UnityEngine;
using Zenject;

namespace ArmyClash.Game
{
  public class GameBootstrapper : MonoBehaviour
  {
    private ISystemFactory _systemFactory;
    private DiContainer _diContainer;

    private World _world;
    private SystemsGroup _updateSystems;
    private Entity _battleStateEntity;

    private IDisposable _disposable;

    [Inject]
    private void Construct(ISystemFactory systemFactory, DiContainer diContainer)
    {
      _systemFactory = systemFactory;
      _diContainer = diContainer;
    }

    private void Start()
    {
      _world = World.Create();
      _diContainer.Bind<World>().FromInstance(_world).AsSingle();

      _battleStateEntity = _world.CreateEntity();
      _battleStateEntity.AddComponent<BattleStateComponent>().IsRunning = true;

      var spawnSystem = _systemFactory.Create<ArmySpawnSystem>();
      spawnSystem.OnAwake();

      _updateSystems = _world.CreateSystemsGroup();
      _updateSystems.AddSystem(_systemFactory.Create<TargetAcquireSystem>());
      _updateSystems.AddSystem(_systemFactory.Create<MoveToTargetSystem>());
      _updateSystems.AddSystem(_systemFactory.Create<AttackSystem>());
      _updateSystems.AddSystem(_systemFactory.Create<CooldownTickSystem>());
      _updateSystems.AddSystem(_systemFactory.Create<DeathSystem>());
      _updateSystems.AddSystem(_systemFactory.Create<WinConditionSystem>());

      _disposable = Observable.EveryUpdate().Subscribe(_ => _updateSystems?.Update(Time.deltaTime));
    }

    private void OnDestroy()
    {
      _disposable?.Dispose();
      
      if (_updateSystems != null)
      {
        _updateSystems.Dispose();
        _updateSystems = null;
      }

      if (_world != null)
      {
        _world.Dispose();
        _world = null;
      }
    }
  }
}