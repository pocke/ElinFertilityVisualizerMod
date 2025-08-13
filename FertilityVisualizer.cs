using System;
using System.Collections.Generic;
using System.IO;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace FertilityVisualizer;

internal static class ModInfo
{
  internal const string Guid = "me.pocke.fertility-visualizer";
  internal const string Name = "Fertility Visualizer";
  internal const string Version = "1.0.0";
}

[BepInPlugin(ModInfo.Guid, ModInfo.Name, ModInfo.Version)]
internal class FertilityVisualizer : BaseUnityPlugin
{
  internal static FertilityVisualizer Instance { get; private set; }

  public void Awake()
  {
    Instance = this;

    Settings.format = Config.Bind("Settings", "format", "{WithSeed} ({Original}) / {Max}", "The format for displaying fertility data");

    new Harmony(ModInfo.Guid).PatchAll();
  }

  public static void Log(object message)
  {
    Instance.Logger.LogInfo(message);
  }
}
