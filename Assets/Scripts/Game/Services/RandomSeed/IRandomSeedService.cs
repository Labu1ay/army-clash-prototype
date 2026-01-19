namespace ArmyClash.Game.Services.RandomSeed
{
  public interface IRandomSeedService
  {
    int RandomSeed { get; }
    void SetRandomSeed(int randomSeed);
  }
}