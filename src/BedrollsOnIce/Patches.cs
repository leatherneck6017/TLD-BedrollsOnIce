using HarmonyLib;
using Il2Cpp;

namespace BedrollsOnIce
{
    internal static class Patches
    {
        // vanilla rejects a bedroll if any of its vis points is over a collider tagged "Ice". This is the only place that check lives,
        // and it's only called while a bedroll is being placed. The vis point raycasts and every other placement rule still run.
        [HarmonyPatch(typeof(PlayerManager), "BedrollOnIce")]
        private static class BedrollOnIcePatch
        {
            private static bool Prefix(ref bool __result)
            {
                __result = false;
                return false;
            }
        }
    }
}
