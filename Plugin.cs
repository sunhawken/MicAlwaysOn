using BepInEx;
using HarmonyLib;

namespace MicAlwaysOn
{
    [BepInPlugin("vam.micalwayson", "MicAlwaysOn", "1.1.0")]
    public class MicAlwaysOnPlugin : BaseUnityPlugin
    {
        void Awake()
        {
            new Harmony("vam.micalwayson").PatchAll();
        }
    }

    // After the mic component initializes, force it into always-on mode
    [HarmonyPatch(typeof(OVRLipSyncMicInput), "Start")]
    static class Patch_MicStart
    {
        static void Postfix(OVRLipSyncMicInput __instance)
        {
            __instance.micControl = OVRLipSyncMicInput.micActivation.ConstantSpeak;
            __instance.StartMicrophone();
        }
    }
}
