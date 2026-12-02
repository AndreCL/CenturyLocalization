using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Resources;
using System.Runtime.CompilerServices;
using CenturyLocalization.GameSettings;
using TextsResources = CenturyLocalization.Texts.Texts;

[assembly: InternalsVisibleTo("LocalizationTests")]
namespace CenturyLocalization
{
    public class Localization
    {
        public CultureInfo CurrentLanguage { get; set; }

        private readonly ResourceManager _resourceManager;
        private readonly ResourceManager _countryNamesResourceManager;
        private readonly ResourceManager _actionsResourceManager;
        private readonly ResourceManager _populationAttributesManager;
        private readonly ResourceManager _warNamesManager;
        private readonly ResourceManager _eventsManager;
        private readonly ResourceManager _endScreenManager;
        private readonly ResourceManager _battleNamesManager;
        private readonly ResourceManager _diplomacyManager;
        private readonly ResourceManager _allianceNamesManager;
        private readonly ResourceManager _provinceNamesManager;
        private readonly ResourceManager _cultureNamesManager;
        private readonly ResourceManager _gameSettingsManager;

        public Localization()
        {
            _resourceManager = TextsResources.ResourceManager;
            _countryNamesResourceManager = CountryNames.CountryNames.ResourceManager;
            _actionsResourceManager = Actions.Actions.ResourceManager;
            _populationAttributesManager = PopulationAttributes.PopulationAttributes.ResourceManager;
            _warNamesManager = WarNames.WarNames.ResourceManager;
            _eventsManager = Events.Events.ResourceManager;
            _endScreenManager = EndScreen.EndScreen.ResourceManager;
            _battleNamesManager = BattleNames.BattleNames.ResourceManager;
            _diplomacyManager = Diplomacy.Diplomacy.ResourceManager;
            _allianceNamesManager = AllianceNames.AllianceNames.ResourceManager;
            _provinceNamesManager = ProvinceNames.ProvinceNames.ResourceManager;
            _cultureNamesManager = CultureNames.CultureNames.ResourceManager;
            _gameSettingsManager = GameSettings.GameSettings.ResourceManager;

            // Lookup order used by GetText; also the source of keys for GetAllKeys.
            _allResourceManagers =
            [
                _resourceManager,
                _countryNamesResourceManager,
                _actionsResourceManager,
                _populationAttributesManager,
                _warNamesManager,
                _eventsManager,
                _endScreenManager,
                _battleNamesManager,
                _diplomacyManager,
                _allianceNamesManager,
                _provinceNamesManager,
                _cultureNamesManager,
                _gameSettingsManager
            ];

            CurrentLanguage = CultureInfo.CurrentUICulture;
        }

        private readonly ResourceManager[] _allResourceManagers;

        public string GetText(string name)
        {
            return GetText(name, CurrentLanguage);
        }

        public string GetText(string name, CultureInfo cultureInfo)
        {
            foreach (var manager in _allResourceManagers)
            {
                var value = manager.GetString(name, cultureInfo);
                if (value != null)
                    return value;
            }

            return _resourceManager.GetString("error_string_not_found", cultureInfo);
        }

        /// <summary>
        /// Returns the distinct, ordinally sorted keys recognized by <see cref="GetText(string)"/>
        /// across all localization categories (based on the neutral/default resources).
        /// </summary>
        public IEnumerable<string> GetAllKeys()
        {
            return _allResourceManagers
                .Select(m => m.GetResourceSet(CultureInfo.InvariantCulture, true, true))
                .Where(set => set != null)
                .SelectMany(set => set.Cast<System.Collections.DictionaryEntry>())
                .Where(e => e.Value is string)
                .Select(e => (string)e.Key)
                .Distinct(StringComparer.Ordinal)
                .OrderBy(k => k, StringComparer.Ordinal)
                .ToList();
        }



        // Hardcoded list of cultures that have satellite resource assemblies.
        // Update this list when adding or removing a language from the .resx files.
        private static readonly string[] _supportedCultureNames =
        [
            "en", "ar", "da", "de", "es", "id", "nl", "pt-BR", "pt-PT", "ru", "sk", "tr", "fr"
        ];

        public IEnumerable<string> GetAllCountryNames()
        {
            return GetAllCountryNames(CurrentLanguage);
        }

        public IEnumerable<string> GetAllCountryNames(CultureInfo cultureInfo)
        {
            var resourceSet = _countryNamesResourceManager.GetResourceSet(cultureInfo, true, true);
            if (resourceSet == null)
                return [];

            return resourceSet.Cast<System.Collections.DictionaryEntry>()
                .Select(e => e.Value?.ToString())
                .Where(v => v != null)
                .OrderBy(v => v)
                .ToList();
        }

        public IEnumerable<CultureInfo> GetAvailableCultures(string neutralCultureName = "en")
        {
            return _supportedCultureNames
                .Select(name => new CultureInfo(name))
                .OrderBy(c => c.NativeName, StringComparer.CurrentCultureIgnoreCase)
                .ToList();
        }
    }
}
