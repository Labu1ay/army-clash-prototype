using Scellecs.Morpeh;
using UnityEngine;
using ArmyClash.ECS.Components;
using ArmyClash.Config;
using ArmyClash.Config.TypesData;
using ArmyClash.Game.Services.RandomSeed;
using ArmyClash.Utils;

namespace ArmyClash.ECS.Systems
{
  public class ArmySpawnSystem : IInitializer
  {
    private IRandomSeedService _randomSeedService;
    private BattleConfig _setup;
    private Material _material;
    private World _world;

    public ArmySpawnSystem(IRandomSeedService randomSeedService, Material material, BattleConfig setup, World world)
    {
      _randomSeedService = randomSeedService;
      _material = material;
      _setup = setup;
      _world = world;
    }

    public World World { get; set; }

    public void OnAwake()
    {
      Random.InitState(_randomSeedService.RandomSeed);

      SpawnArmy(0, new Vector3(-_setup.SpawnLineSpacing / 2f, 0, 0));
      SpawnArmy(1, new Vector3(_setup.SpawnLineSpacing / 2f, 0, 0));
    }

    private void SpawnArmy(int teamId, Vector3 centerPosition)
    {
      int unitsPerRow = Mathf.CeilToInt(Mathf.Sqrt(_setup.UnitsPerTeam));
      int currentIndex = 0;

      for (int row = 0; row < unitsPerRow; row++)
      {
        for (int col = 0; col < unitsPerRow; col++)
        {
          if (currentIndex >= _setup.UnitsPerTeam)
            return;

          ShapeType shape = (ShapeType)Random.Range(1, _setup.GetShapeModifierCount() + 1);
          SizeType size = (SizeType)Random.Range(1, _setup.GetSizeModifierCount() + 1);
          ColorType color = (ColorType)Random.Range(1, _setup.GetColorModifierCount() + 1);

          Vector3 offset = new Vector3(
            (col - unitsPerRow / 2f) * _setup.UnitSpacing,
            0,
            (row - unitsPerRow / 2f) * _setup.UnitSpacing
          );

          Vector3 position = centerPosition + offset;
          SpawnUnit(teamId, shape, size, color, position);

          currentIndex++;
        }
      }
    }

    private void SpawnUnit(int teamId, ShapeType shape, SizeType size, ColorType color, Vector3 position)
    {
      var entity = _world.CreateEntity();

      entity.AddComponent<UnitTag>();
      entity.AddComponent<TeamComponent>().TeamId = teamId;

      var shapeModifier = _setup.GetShapeModifier(shape);
      var sizeModifier = _setup.GetSizeModifier(size);
      var colorModifier = _setup.GetColorModifier(color);

      var stats = StatsCalculator.Calculate(_setup.BaseStats, shapeModifier, sizeModifier, colorModifier);
      entity.AddComponent<StatsComponent>() = stats;

      entity.AddComponent<TargetComponent>().Target = default;
      entity.AddComponent<AttackCooldownComponent>().TimeLeft = 0f;
      entity.AddComponent<MoveComponent>().StoppingDistance = _setup.StoppingDistance;

      var primitiveType = _setup.VisualConfig.GetPrimitiveType(shape);
      var go = GameObject.CreatePrimitive(primitiveType);
      go.name = $"Unit_Team{teamId}_{shape}_{size}_{color}";

      go.transform.position = position;
      float scale = _setup.VisualConfig.GetScale(size);
      go.transform.localScale = Vector3.one * scale;

      var renderer = go.GetComponent<Renderer>();
      var material = new Material(_material)
      {
        color = _setup.VisualConfig.GetColor(color)
      };
      renderer.material = material;

      entity.AddComponent<TransformRefComponent>().Transform = go.transform;
    }

    public void Dispose()
    {
    }
  }
}