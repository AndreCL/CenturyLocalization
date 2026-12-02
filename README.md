# CenturyLocalization
Open source implementation of localization for Century

![Nuget](https://github.com/AndreCL/CenturyLocalization/workflows/Nuget/badge.svg)  ![CodeQL](https://github.com/AndreCL/CenturyLocalization/workflows/CodeQL/badge.svg)  ![Unit tests](https://github.com/AndreCL/CenturyLocalization/workflows/Unit%20tests/badge.svg)  <a href="https://www.nuget.org/packages/CenturyLocalization" alt="Nuget Package"><img src="https://img.shields.io/nuget/v/CenturyLocalization.svg?logo=nuget" title="Go To Nuget Package" alt="Nuget Package"/></a>

## Getting started:

1. Install Visual Studio Community
2. Install ResX Resource Manager add-on
3. Contribute with translation
4. Make a pull request

## Languages:

* English
* Arabic
* Danish
* Dutch
* German 
* Indonesian
* Russian 
* Spanish
* Turkish
* Portuguese (Brazil)
* Portuguese (Portugal)
* Slovak
* French

## Adding a language:
* Create Actions file
* Create CountryNames file
* Create EndScreen file
* Create Events file
* Create PopulationAttributes file
* Create WarNames file
* Create Texts file
* Create BattleNames file
* Create Diplomacy file
* Create AllianceNames file
* Create ProvinceNames file
* Create CultureNames file
* Create GameSettings file
* Add language to Localization._supportedCultureNames
* Run unit tests

# Adding a localization category
* Create the category folder with a base .resx (and its Designer.cs) and one .resx per language
* Add the base .resx as an EmbeddedResource (ResXFileCodeGenerator) in CenturyLocalization.csproj
* Add a ResourceManager field to Localization and add it to Localization._allResourceManagers (used by GetText and GetAllKeys)
* Add to DataConsistencyTests
* Run unit tests
