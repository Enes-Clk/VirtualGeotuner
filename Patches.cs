using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace VirtualGeotuner
{
    /// <summary>
    /// Tüm gayzer prefab'ları (IEntityConfig / IMultiEntityConfig kayıtları) Assets.AddPrefab üzerinden geçer.
    /// Bileşenler prefab'a eklendiği için [Serialize] virtualLevel alanı kayıt/yükleme arasında korunur.
    /// </summary>
    [HarmonyPatch(typeof(Assets), "AddPrefab")]
    internal static class AssetsAddPrefabPatch
    {
        private static void Postfix(KPrefabID prefab)
        {
            if (prefab == null)
                return;

            GameObject go = prefab.gameObject;
            if (go == null || go.GetComponent<Geyser>() == null)
                return;

            go.AddOrGet<VirtualGeotuner>();
            go.AddOrGet<VirtualGeotunerDecreaseButton>();
        }
    }

    /// <summary>
    /// Geyser.OnSpawn sonrası çalışır: kayıtlı virtualLevel değeri yeniden uygulanır ve
    /// ApplyConfigurationEmissionValues güncel modifier ile tetiklenir.
    /// </summary>
    [HarmonyPatch(typeof(Geyser), "OnSpawn")]
    internal static class GeyserOnSpawnPatch
    {
        private static void Postfix(Geyser __instance)
        {
            if (__instance == null)
                return;

            GameObject go = __instance.gameObject;
            go.AddOrGet<VirtualGeotunerDecreaseButton>();
            go.AddOrGet<VirtualGeotuner>().Initialize();
        }
    }

    /// <summary>
    /// Oyun, SidescreenEnabled() sonucunu yalnızca panel görünürlüğünde kullanıyor; tek tek butonları gizlemiyor.
    /// Devre dışı bırakılan mod butonları listeden çıkarılıp panel yeniden çizilir; böylece gayzer analiz
    /// edilmeden butonlar görünmez.
    /// </summary>
    [HarmonyPatch(typeof(ButtonMenuSideScreen), "SetTarget")]
    internal static class ButtonMenuSideScreenSetTargetPatch
    {
        private static readonly FieldInfo TargetsField = AccessTools.Field(typeof(ButtonMenuSideScreen), "targets");
        private static readonly MethodInfo RefreshMethod = AccessTools.Method(typeof(ButtonMenuSideScreen), "Refresh");

        private static void Postfix(ButtonMenuSideScreen __instance)
        {
            if (__instance == null || TargetsField == null || RefreshMethod == null)
                return;

            List<ISidescreenButtonControl> targets = TargetsField.GetValue(__instance) as List<ISidescreenButtonControl>;
            if (targets == null)
                return;

            int removed = targets.RemoveAll(IsHiddenModButton);
            if (removed > 0)
                RefreshMethod.Invoke(__instance, null);
        }

        private static bool IsHiddenModButton(ISidescreenButtonControl control)
        {
            bool isModButton = control is VirtualGeotuner || control is VirtualGeotunerDecreaseButton;
            return isModButton && !control.SidescreenEnabled();
        }
    }
}
