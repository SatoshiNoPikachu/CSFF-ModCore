using HarmonyLib;
using ModCore.Services;

namespace ModCore.Patcher;

[HarmonyPatch(typeof(LocalizationManager))]
public static class LocalizationManagerPatch
{
    [HarmonyPostfix, HarmonyPatch("LoadLanguage")]
    public static IEnumerator LoadLanguage_Postfix(IEnumerator __result)
    {
        while (__result.MoveNext()) yield return __result.Current;
        
        LocalizationService.LoadLanguage();
    }
}