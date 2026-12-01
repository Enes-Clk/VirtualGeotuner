using HarmonyLib;
using KMod;
using UnityEngine;

namespace VirtualGeotuner
{
    public class Mod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
        {
            // base.OnLoad, bu assembly'deki tüm [HarmonyPatch] sınıflarını uygular;
            // ayrıca PatchAll çağırmak yamaları iki kez uygular.
            base.OnLoad(harmony);

            Debug.Log("[VirtualGeotuner] Mod loaded (v1.0.0).");
        }
    }
}
