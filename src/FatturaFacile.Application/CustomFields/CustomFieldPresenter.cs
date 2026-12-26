// <copyright file="CustomFieldPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Adds to the stored values the texts a client shows without further lookups.</summary>
/// <param name="references">The referenced records.</param>
public sealed class CustomFieldPresenter(CustomFieldReferences references)
{
    /// <summary>Presents the values of a record.</summary>
    /// <param name="definitions">The active definitions of the entity.</param>
    /// <param name="values">The values of the record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The values and their display texts.</returns>
    public Task<CustomFieldRecordDto> PresentAsync(
        IReadOnlyList<CustomFieldDefinition> definitions,
        IReadOnlyDictionary<string, object?> values,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        ArgumentNullException.ThrowIfNull(values);
        return PresentCoreAsync(definitions, values, cancellationToken);
    }

    private static object OptionLabels(CustomFieldDefinition definition, object value)
    {
        var labels = new Dictionary<string, string>(StringComparer.Ordinal);
        var config = CustomFieldJson.ParseObject(definition.ConfigJson);
        if (config.TryGetProperty("options", out var options) && options.ValueKind == JsonValueKind.Array)
        {
            for (var index = 0; index < options.GetArrayLength(); index++)
            {
                var option = options[index];
                if (option.ValueKind == JsonValueKind.Object && option.TryGetProperty("value", out var raw))
                {
                    var key = CustomFieldScalars.Text(CustomFieldScalars.FromJson(raw));
                    labels[key] = option.TryGetProperty("label", out var label) && label.ValueKind == JsonValueKind.String ? label.GetString()! : key;
                }
            }
        }

        string Label(object? item) => labels.GetValueOrDefault(CustomFieldScalars.Text(item)) ?? CustomFieldScalars.Text(item);
        return value is IReadOnlyList<object?> list ? list.Select(Label).ToList() : Label(value);
    }

    private async Task<CustomFieldRecordDto> PresentCoreAsync(
        IReadOnlyList<CustomFieldDefinition> definitions,
        IReadOnlyDictionary<string, object?> values,
        CancellationToken cancellationToken)
    {
        var display = new Dictionary<string, object?>(StringComparer.Ordinal);
        var labels = await references.LabelsAsync(definitions, [values], cancellationToken).ConfigureAwait(false);
        foreach (var definition in definitions)
        {
            if (values.GetValueOrDefault(definition.Key) is not { } value)
            {
                continue;
            }

            if (string.Equals(definition.Type, CustomFieldTypes.Formula, StringComparison.Ordinal))
            {
                display[definition.Key] = value;
            }
            else if (string.Equals(definition.Type, CustomFieldTypes.Select, StringComparison.Ordinal)
                || string.Equals(definition.Type, CustomFieldTypes.Multiselect, StringComparison.Ordinal))
            {
                display[definition.Key] = OptionLabels(definition, value);
            }
            else if (string.Equals(definition.Type, CustomFieldTypes.EntityReference, StringComparison.Ordinal))
            {
                var config = CustomFieldJson.ParseObject(definition.ConfigJson);
                var target = config.TryGetProperty("target_entity", out var raw) && raw.ValueKind == JsonValueKind.String ? raw.GetString()! : string.Empty;
                display[definition.Key] = labels.GetValueOrDefault((target, CustomFieldScalars.Text(value)));
            }
        }

        return new CustomFieldRecordDto(values, display);
    }
}
