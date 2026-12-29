using HarmonyLib;
using Vintagestory.API.Common;

namespace Verticality.Moves.Crawl
{
    // Avoid the invalid standing-clearance query while the short
    // crawl collision box is still installed.
    [HarmonyPatch(typeof(EntityPlayer), "canStandUp")]
    public static class CrawlPatch
    {
        [HarmonyPrefix]
        public static bool CanStandUpPrefix(EntityPlayer __instance, ref bool __result)
        {
            if (__instance.Properties.CollisionBoxSize.Y <= 1f)
            {
                __result = false;
                return false;
            }

            return true;
        }
    }
}
