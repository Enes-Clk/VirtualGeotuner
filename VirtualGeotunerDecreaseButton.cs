using UnityEngine;

namespace VirtualGeotuner
{
    /// <summary>
    /// Tek bir KMonoBehaviour yalnızca bir ISidescreenButtonControl sağlayabildiği için
    /// "azalt" butonu ayrı bir hafif bileşen olarak gayzere eklenir.
    /// </summary>
    public class VirtualGeotunerDecreaseButton : KMonoBehaviour, ISidescreenButtonControl
    {
        private const string TitleText = "Virtual Geotune";

        private VirtualGeotuner owner;
        private ButtonMenuTextOverride textOverride;
        private bool hasTextOverride;

        private VirtualGeotuner Owner
        {
            get
            {
                if (owner == null)
                    owner = GetComponent<VirtualGeotuner>();
                return owner;
            }
        }

        public string SidescreenButtonText
        {
            get
            {
                string overrideText = hasTextOverride ? (string)textOverride.Text : null;
                if (!string.IsNullOrEmpty(overrideText))
                    return overrideText;

                VirtualGeotuner target = Owner;
                int total = target != null ? target.TotalLevel : 0;
                int max = target != null ? target.MaxLevel : GeoTunerConfig.MAX_GEOTUNED;
                return TitleText + " - (Current: " + total + "/" + max + ")";
            }
        }

        public string SidescreenButtonTooltip
        {
            get
            {
                VirtualGeotuner target = Owner;
                if (target == null)
                    return TitleText;

                return "Removes a virtual geotuning level.\n"
                    + "Physical: " + (target.TotalLevel - target.VirtualLevel) + ", Virtual: " + target.VirtualLevel
                    + ", Total: " + target.TotalLevel + "/" + target.MaxLevel;
            }
        }

        public string SidescreenTitle
        {
            get { return TitleText; }
        }

        public void SetButtonTextOverride(ButtonMenuTextOverride textOverride)
        {
            this.textOverride = textOverride;
            hasTextOverride = true;
        }

        public bool SidescreenEnabled()
        {
            VirtualGeotuner target = Owner;
            return target != null && target.IsStudied();
        }

        public bool SidescreenButtonInteractable()
        {
            VirtualGeotuner target = Owner;
            return target != null && target.IsStudied() && target.VirtualLevel > 0;
        }

        public void OnSidescreenButtonPressed()
        {
            VirtualGeotuner target = Owner;
            if (target != null)
                target.Decrease();
        }

        public int HorizontalGroupID()
        {
            return -1;
        }

        public int ButtonSideScreenSortOrder()
        {
            return 101;
        }
    }
}
