using System;
using HarmonyLib;

namespace FertilityVisualizer;

[HarmonyPatch]
public static class Patch
{
  [HarmonyPrefix, HarmonyPatch(typeof(WidgetStatsBar), nameof(WidgetStatsBar.Add))]
  public static void WidgetStatsBar_Build_Postfix(WidgetStatsBar __instance, string id, ref Func<string> func)
  {
    if (id != "fertility")
    {
      return;
    }

    var w = __instance;
    var format = "{WithSeed} ({Original}) / {Max}";

    func = delegate
    {
      if (EMono.Branch != null || EMono._zone is Zone_Tent)
      {
        return format.Replace("{WithSeed}", WithSeedFertility().ToString())
                     .Replace("{Original}", OriginalFertility().ToString())
                     .Replace("{Max}", MaxFertility().ToString());
      }
      else
      {
        return "";
      }
    };
  }

  static int MaxFertility()
  {
    return EMono._zone.MaxSoil;
  }

  static int OriginalFertility()
  {
    return MaxFertility() - EMono._zone.GetSoilCost();
  }

  static int WithSeedFertility()
  {
    int original = OriginalFertility();
    int seedCost = 0;
    EClass._zone.map.bounds.ForeachCell(delegate(Cell cell)
    {
      cell.Things.Each(thing =>
      {
        if (thing.IsInstalled && thing.trait is TraitSeed seed)
        {
          seedCost += seed.row.costSoil;
        }
      });
    });

    return original - seedCost / 10;
  }
}
