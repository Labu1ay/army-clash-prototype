using ArmyClash.Game.Services.Systems;
using UnityEngine;
using Zenject;

namespace ArmyClash.Game.Services
{
  public class GameServicesInstaller : MonoInstaller
  {
    [SerializeField] private Material _unitMaterial;
    
    public override void InstallBindings()
    {
      Container.Bind<Material>().FromInstance(_unitMaterial).AsSingle();
      Container.Bind<ISystemFactory>().To<SystemFactory>().AsSingle();
    }
  }
}