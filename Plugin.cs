using BepInEx;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace Manipulador;

[BepInPlugin("com.manipulador.mod", "Manipulador", "0.1.0")]
[BepInProcess("Among Us.exe")]
public class ManipuladorPlugin : BasePlugin
{
    public override void Load()
    {
        new Harmony("com.manipulador.mod").PatchAll();
        Log.LogInfo("Manipulador carregado!");
    }
}

// Mostra o nome do mod embaixo do ping, pra saber que funcionou
[HarmonyPatch(typeof(PingTracker), nameof(PingTracker.Update))]
public static class AvisoPatch
{
    public static void Postfix(PingTracker __instance)
    {
        __instance.text.text += "\nManipulador v0.1";
    }
}
