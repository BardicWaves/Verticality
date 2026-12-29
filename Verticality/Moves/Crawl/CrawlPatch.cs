using HarmonyLib;
using Vintagestory.API.Common;

namespace Verticality.Moves.Crawl
{
    // Vintage Story 1.23's canStandUp() builds a standing-clearance collision
    // query that is invalid for the intentionally short crawl collision box.
    // While crawling, report that the player cannot stand up and skip that query.
    [HarmonyPatch(typeof(EntityPlayer), "canStandUp")]
    public static class CrawlPatch
    {
        [HarmonyPrefix]
        public static bool CanStandUpPrefix(EntityPlayer __instance, ref bool __result)
        {
            EntityBehaviorCrawl crawl = __instance.GetBehavior<EntityBehaviorCrawl>();
            if (crawl == null || !crawl.IsCrawling) return true;

            __result = false;
            return false;
        }
    }
}
