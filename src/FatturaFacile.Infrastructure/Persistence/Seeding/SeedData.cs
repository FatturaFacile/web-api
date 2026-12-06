// <copyright file="SeedData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Reads the seed files embedded in the assembly.
/// </summary>
public static class SeedData
{
    /// <summary>
    /// The resource of the module access rules exported from Laravel "config/permissions.php".
    /// </summary>
    public const string ModulePermissionsResource = "FatturaFacile.Infrastructure.Seeding.module-permissions.json";

    /// <summary>
    /// The resource of the core translations, keyed by locale then by "group.key".
    /// </summary>
    public const string CoreTranslationsResource = "FatturaFacile.Infrastructure.Seeding.core-translations.json";

    /// <summary>
    /// The embedded resource of the standard charts of accounts.
    /// </summary>
    public const string ChartTemplatesResource = "FatturaFacile.Infrastructure.Seeding.chart-templates.json";

    /// <summary>
    /// The prefix of the resources of the per-slice translation files ("Data/translations/*.json"), merged over the core file.
    /// </summary>
    public const string SliceTranslationsPrefix = "FatturaFacile.Infrastructure.Seeding.translations.";

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    /// <summary>
    /// Reads the module access rules.
    /// </summary>
    /// <returns>The rules.</returns>
    public static ModulePermissionSeedFile ReadModulePermissions() => Read<ModulePermissionSeedFile>(ModulePermissionsResource);

    /// <summary>
    /// Reads the standard charts of accounts (Laravel "ChartOfAccountTemplateSeeder::definitions").
    /// </summary>
    /// <returns>The templates by key.</returns>
    public static IReadOnlyDictionary<string, ChartTemplateSeed> ReadChartTemplates() =>
        Read<Dictionary<string, ChartTemplateSeed>>(ChartTemplatesResource);

    /// <summary>
    /// Reads the core translations.
    /// </summary>
    /// <returns>The translations keyed by locale then by "group.key".</returns>
    public static IReadOnlyDictionary<string, Dictionary<string, string>> ReadCoreTranslations()
    {
        var merged = Read<Dictionary<string, Dictionary<string, string>>>(CoreTranslationsResource);
        var assembly = typeof(SeedData).Assembly;
        foreach (var name in assembly.GetManifestResourceNames().Where(n => n.StartsWith(SliceTranslationsPrefix, StringComparison.Ordinal)).Order(StringComparer.Ordinal))
        {
            foreach (var (locale, entries) in Read<Dictionary<string, Dictionary<string, string>>>(name))
            {
                if (!merged.TryGetValue(locale, out var target))
                {
                    target = [with(StringComparer.Ordinal)];
                    merged[locale] = target;
                }

                foreach (var (key, value) in entries)
                {
                    target[key] = value;
                }
            }
        }

        return merged;
    }

    /// <summary>
    /// Deserializes an embedded JSON resource.
    /// </summary>
    /// <typeparam name="T">The target type.</typeparam>
    /// <param name="resourceName">The logical resource name.</param>
    /// <returns>The deserialized value.</returns>
    /// <exception cref="InvalidOperationException">The resource is missing or empty.</exception>
    public static T Read<T>(string resourceName)
    {
        using var stream = typeof(SeedData).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"The seed resource '{resourceName}' is missing.");
        return JsonSerializer.Deserialize<T>(stream, JsonOptions)
            ?? throw new InvalidOperationException($"The seed resource '{resourceName}' is empty.");
    }
}
