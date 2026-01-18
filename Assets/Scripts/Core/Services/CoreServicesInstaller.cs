using ArmyClash.Core.Services.AssetProvider;
using ArmyClash.Core.Services.CurtainProvider;
using ArmyClash.Core.Services.SceneLoader;
using Zenject;

namespace ArmyClash.Core.Services
{
  public class CoreServicesInstaller : MonoInstaller
  {
    public override void InstallBindings()
    {
      Container.Bind<IAssetService>().To<AssetService>().AsSingle();
      Container.Bind<ILoadingCurtainProvider>().To<LoadingCurtainProvider>().AsSingle();
      Container.Bind<ISceneLoaderService>().To<SceneLoaderService>().AsSingle();
    }
  }
}