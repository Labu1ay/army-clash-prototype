using Scellecs.Morpeh;

namespace ArmyClash.Game.Services.Systems
{
  public interface ISystemFactory
  {
    T Create<T>() where T : IInitializer;
    T Create<T>(params object[] args) where T : IInitializer;
  }
}