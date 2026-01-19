using UnityEngine;
using Zenject;

namespace ArmyClash.Config
{
  public class ConfigsInstaller : MonoInstaller
  {
    [SerializeField] private BattleConfig _battleConfig;
    
    public override void InstallBindings()
    {
      Container.Bind<BattleConfig>().FromInstance(_battleConfig).AsSingle();
    }
  }
}