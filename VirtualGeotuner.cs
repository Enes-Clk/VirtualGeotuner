using System.Collections.Generic;
using KSerialization;
using UnityEngine;

namespace VirtualGeotuner
{
    /// <summary>
    /// Gayzerlere eklenen sanal geotuning bileşeni.
    /// Vanilla geotuning limiti (GeoTunerConfig.MAX_GEOTUNED) fiziksel + sanal toplam üzerinden uygulanır.
    /// </summary>
    public class VirtualGeotuner : KMonoBehaviour, ISidescreenButtonControl
    {
        private const string OriginPrefix = "VirtualGeotuner_";
        private const string VanillaOriginPrefix = "GeoTuner";
        private const string TitleText = "Virtual Geotune";

        [Serialize]
        private int virtualLevel;

        // RemoveModification struct eşitliği kullandığı için uyguladığımız kayıtların birebir kopyaları tutulur.
        private readonly List<Geyser.GeyserModification> appliedModifications = new List<Geyser.GeyserModification>();

        private Geyser geyser;
        private Studyable studyable;
        private ButtonMenuTextOverride textOverride;
        private bool hasTextOverride;
        private int studyCompleteHandle = -1;
        private int geotunerChangeHandle = -1;

        public int VirtualLevel
        {
            get { return virtualLevel; }
        }

        public int MaxLevel
        {
            get { return GeoTunerConfig.MAX_GEOTUNED; }
        }

        public int TotalLevel
        {
            get { return CountPhysicalTunings() + virtualLevel; }
        }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            Initialize();
        }

        protected override void OnCleanUp()
        {
            if (studyCompleteHandle != -1)
            {
                Unsubscribe(studyCompleteHandle);
                studyCompleteHandle = -1;
            }
            if (geotunerChangeHandle != -1)
            {
                Unsubscribe(geotunerChangeHandle);
                geotunerChangeHandle = -1;
            }
            base.OnCleanUp();
        }

        /// <summary>
        /// Bağlantıları kurar ve kayıtlı virtualLevel değerini gayzere yeniden uygular.
        /// Birden fazla kez çağrılabilir (prefab + OnSpawn).
        /// </summary>
        public void Initialize()
        {
            geyser = GetComponent<Geyser>();
            studyable = GetComponent<Studyable>();
            if (geyser == null)
                return;

            if (studyCompleteHandle == -1)
                studyCompleteHandle = Subscribe((int)GameHashes.StudyComplete, OnStudyComplete);
            if (geotunerChangeHandle == -1)
                geotunerChangeHandle = Subscribe((int)GameHashes.GeotunerChange, OnGeotunerChanged);

            ApplyVirtualModifications();
            RefreshDetailsScreen();
        }

        public bool IsStudied()
        {
            if (studyable == null)
                studyable = GetComponent<Studyable>();
            return studyable != null && studyable.Studied;
        }

        public void Increase()
        {
            if (!IsStudied())
                return;
            if (TotalLevel >= MaxLevel)
                return;

            virtualLevel++;
            ApplyVirtualModifications();
            RefreshDetailsScreen();
        }

        public void Decrease()
        {
            if (virtualLevel <= 0)
                return;

            virtualLevel--;
            ApplyVirtualModifications();
            RefreshDetailsScreen();
        }

        private void OnStudyComplete(object data)
        {
            RefreshDetailsScreen();
        }

        private void OnGeotunerChanged(object data)
        {
            // Fiziksel bir geotuner bağlanmış/çözülmüş olabilir: kapasiteyi yeniden değerlendir.
            if (CountPhysicalTunings() + virtualLevel > MaxLevel || virtualLevel != appliedModifications.Count)
            {
                ApplyVirtualModifications();
                RefreshDetailsScreen();
            }
        }

        private void ApplyVirtualModifications()
        {
            if (geyser == null)
                return;

            for (int i = 0; i < appliedModifications.Count; i++)
                geyser.RemoveModification(appliedModifications[i]);
            appliedModifications.Clear();

            int capacity = Mathf.Max(0, MaxLevel - CountPhysicalTunings());
            if (virtualLevel > capacity)
                virtualLevel = capacity;
            if (virtualLevel < 0)
                virtualLevel = 0;

            Geyser.GeyserModification template = BuildTemplateModification();
            for (int level = 1; level <= virtualLevel; level++)
            {
                Geyser.GeyserModification modification = template;
                modification.originID = OriginPrefix + level;
                geyser.AddModification(modification);
                appliedModifications.Add(modification);
            }
        }

        private int CountPhysicalTunings()
        {
            if (geyser == null)
                return 0;

            int applied = 0;
            List<Geyser.GeyserModification> modifiers = geyser.modifications;
            if (modifiers != null)
            {
                for (int i = 0; i < modifiers.Count; i++)
                {
                    string origin = modifiers[i].originID;
                    if (!string.IsNullOrEmpty(origin) && origin.StartsWith(VanillaOriginPrefix))
                        applied++;
                }
            }

            int assigned;
            try
            {
                assigned = geyser.GetAmountOfGeotunersPointingThisGeyser();
            }
            catch
            {
                assigned = 0;
            }

            return Mathf.Max(applied, assigned);
        }

        private Geyser.GeyserModification BuildTemplateModification()
        {
            GeoTunerConfig.GeotunedGeyserSettings settings;
            if (!TryGetGeyserSettings(out settings))
            {
                // Güvenli varsayılan: DEFAULT_CATEGORY değerleri (kütle +%10, sıcaklık +10 K).
                return new Geyser.GeyserModification
                {
                    massPerCycleModifier = 0.1f,
                    temperatureModifier = 10f
                };
            }

            Geyser.GeyserModification template = settings.template;
            return new Geyser.GeyserModification
            {
                massPerCycleModifier = template.massPerCycleModifier,
                temperatureModifier = template.temperatureModifier,
                iterationDurationModifier = template.iterationDurationModifier,
                iterationPercentageModifier = template.iterationPercentageModifier,
                yearDurationModifier = template.yearDurationModifier,
                yearPercentageModifier = template.yearPercentageModifier,
                maxPressureModifier = template.maxPressureModifier,
                modifyElement = template.modifyElement,
                newElement = template.newElement
            };
        }

        private bool TryGetGeyserSettings(out GeoTunerConfig.GeotunedGeyserSettings settings)
        {
            settings = default(GeoTunerConfig.GeotunedGeyserSettings);

            Dictionary<HashedString, GeoTunerConfig.GeotunedGeyserSettings> byType = GeoTunerConfig.geotunerGeyserSettings;
            if (byType != null && geyser != null && geyser.configuration != null && byType.TryGetValue(geyser.configuration.typeId, out settings))
                return true;

            Dictionary<GeoTunerConfig.Category, GeoTunerConfig.GeotunedGeyserSettings> byCategory = GeoTunerConfig.CategorySettings;
            if (byCategory != null && byCategory.TryGetValue(GeoTunerConfig.Category.DEFAULT_CATEGORY, out settings))
                return true;

            return false;
        }

        private void RefreshDetailsScreen()
        {
            DetailsScreen screen = DetailsScreen.Instance;
            if (screen != null && screen.target == gameObject)
                screen.Refresh(gameObject);
        }

        private string GetButtonText(string sign)
        {
            return TitleText + " " + sign + " (Current: " + TotalLevel + "/" + MaxLevel + ")";
        }

        private string GetButtonTooltip()
        {
            return "Adds or removes a virtual geotuning level. Values are taken from the vanilla GeoTuner table for this geyser type.\n"
                + "Physical: " + CountPhysicalTunings() + ", Virtual: " + virtualLevel + ", Total: " + TotalLevel + "/" + MaxLevel;
        }

        public string SidescreenButtonText
        {
            get
            {
                string overrideText = hasTextOverride ? (string)textOverride.Text : null;
                return string.IsNullOrEmpty(overrideText) ? GetButtonText("+") : overrideText;
            }
        }

        public string SidescreenButtonTooltip
        {
            get { return GetButtonTooltip(); }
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
            return IsStudied();
        }

        public bool SidescreenButtonInteractable()
        {
            return IsStudied() && TotalLevel < MaxLevel;
        }

        public void OnSidescreenButtonPressed()
        {
            Increase();
        }

        public int HorizontalGroupID()
        {
            return -1;
        }

        public int ButtonSideScreenSortOrder()
        {
            return 100;
        }
    }
}
