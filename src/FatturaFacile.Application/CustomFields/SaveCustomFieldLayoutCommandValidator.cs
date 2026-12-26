// <copyright file="SaveCustomFieldLayoutCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Validates <see cref="SaveCustomFieldLayoutCommand"/>.</summary>
public sealed class SaveCustomFieldLayoutCommandValidator : CustomFieldValidator<SaveCustomFieldLayoutCommand>
{
    private const int MaxTabs = 20;
    private const int MaxSections = 30;
    private const int MaxColumns = 4;
    private const int MaxLabel = 120;

    /// <summary>Initializes a new instance of the <see cref="SaveCustomFieldLayoutCommandValidator"/> class.</summary>
    /// <param name="texts">The texts.</param>
    public SaveCustomFieldLayoutCommandValidator(CustomFieldTexts texts)
        : base(texts)
    {
        Check("layout.tabs", c => c.Tabs?.Count switch
        {
            null or 0 => "required",
            > MaxTabs => "max",
            _ => null,
        });
        CheckEach(c => Failures(c.Tabs ?? []));
    }

    private static List<(string Path, string Rule)> Failures(IReadOnlyList<CustomFieldLayoutTabInput> tabs)
    {
        var failures = new List<(string Path, string Rule)>();
        var tabKeys = new HashSet<string>(StringComparer.Ordinal);
        var fields = new HashSet<string>(StringComparer.Ordinal);
        for (var t = 0; t < Math.Min(tabs.Count, MaxTabs); t++)
        {
            var tab = tabs[t];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"layout.tabs.{t}.");
            Add(failures, prefix + "key", Key(tab.Key) ?? (tabKeys.Add(tab.Key!) ? null : "distinct"));
            Add(failures, prefix + "label", RequiredText(tab.Label, MaxLabel));
            var sections = tab.Sections ?? [];
            Add(failures, prefix + "sections", sections.Count switch
            {
                0 => "required",
                > MaxSections => "max",
                _ => null,
            });
            for (var s = 0; s < Math.Min(sections.Count, MaxSections); s++)
            {
                CheckSection(failures, sections[s], string.Create(CultureInfo.InvariantCulture, $"{prefix}sections.{s}."), fields);
            }
        }

        return failures;
    }

    private static void CheckSection(List<(string Path, string Rule)> failures, CustomFieldLayoutSectionInput section, string prefix, HashSet<string> fields)
    {
        Add(failures, prefix + "key", Key(section.Key));
        Add(failures, prefix + "label", section.Label?.Length > MaxLabel ? "max" : null);
        Add(failures, prefix + "columns", section.Columns is < 1 or > MaxColumns ? "between" : null);
        Add(failures, prefix + "fields", section.Fields is null ? "present" : null);
        for (var f = 0; f < (section.Fields?.Count ?? 0); f++)
        {
            Add(failures, string.Create(CultureInfo.InvariantCulture, $"{prefix}fields.{f}"), fields.Add(section.Fields![f]) ? null : "distinct");
        }
    }

    private static string? Key(string? value)
    {
        var malformed = value is not null && IsKey(value) ? null : "regex";
        return string.IsNullOrEmpty(value) ? "required" : malformed;
    }

    private static void Add(List<(string Path, string Rule)> failures, string path, string? rule)
    {
        if (rule is not null)
        {
            failures.Add((path, rule));
        }
    }
}
