using Scellecs.Morpeh;
using Zenject;

namespace ArmyClash.Game.Services.Systems
{
  public class SystemFactory : ISystemFactory
  {
    private readonly DiContainer _container;

    public SystemFactory(DiContainer container) =>
      _container = container;

    public T Create<T>() where T : IInitializer =>
      _container.Instantiate<T>();

    public T Create<T>(params object[] args) where T : IInitializer =>
      _container.Instantiate<T>(args);
  }
}