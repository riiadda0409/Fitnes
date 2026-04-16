using System;
using System.Windows;

namespace Fitnes.Services;

public static class LocalizationService
{
    private const string LocaleDictionaryPrefix = "Resources/Strings.";

    public static string CurrentLanguage { get; private set; } = "uk-UA";

    public static void SetLanguage(string cultureCode)
    {
        var dictionary = new ResourceDictionary
        {
            Source = new Uri($"{LocaleDictionaryPrefix}{cultureCode}.xaml", UriKind.Relative)
        };

        var appResources = Application.Current.Resources.MergedDictionaries;
        for (var i = appResources.Count - 1; i >= 0; i--)
        {
            var source = appResources[i].Source?.OriginalString;
            if (source is not null && source.StartsWith(LocaleDictionaryPrefix, StringComparison.OrdinalIgnoreCase))
            {
                appResources.RemoveAt(i);
            }
        }

        appResources.Add(dictionary);
        CurrentLanguage = cultureCode;
    }
}
