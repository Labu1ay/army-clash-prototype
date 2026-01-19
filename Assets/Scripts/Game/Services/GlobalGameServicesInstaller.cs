using ArmyClash.Game.Services.RandomSeed;
using Zenject;

namespace ArmyClash.Game.Services
{
  public class GlobalGameServicesInstaller : MonoInstaller
  {
    public override void InstallBindings()
    {
      Container.Bind<IRandomSeedService>().To<RandomSeedService>().AsSingle();
    }
  }
}