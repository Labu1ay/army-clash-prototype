namespace ArmyClash.Game.Services.RandomSeed
{
  public class RandomSeedService : IRandomSeedService
  {
    public int RandomSeed { get; private set; } = 12345;
    
    public void SetRandomSeed(int randomSeed) => RandomSeed = randomSeed;
  }
}