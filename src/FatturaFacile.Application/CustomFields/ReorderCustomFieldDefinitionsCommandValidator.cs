// <copyright file="ReorderCustomFieldDefinitionsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Validates <see cref="ReorderCustomFieldDefinitionsCommand"/>.</summary>
public sealed class ReorderCustomFieldDefinitionsCommandValidator : CustomFieldValidator<ReorderCustomFieldDefinitionsCommand>
{
    private const int MaxItems = 500;
    private const int MaxLayoutKey = 64;

    /// <summary>Initializes a new instance of the <see cref="ReorderCustomFieldDefinitionsCommandValidator"/> class.</summary>
    /// <param name="texts">The texts.</param>
    public ReorderCustomFieldDefinitionsCommandValidator(CustomFieldTexts texts)
        : base(texts)
    {
        Check("entity_type", c => c.EntityType switch
        {
            null => "required",
            var entity => CustomFieldEntities.IsKnown(entity) ? null : "in",
        });
        Check("items", c => c.Items.Count switch
        {
            0 => "required",
            > MaxItems => "max",
            _ => null,
        });
        CheckEach(c => c.Items.Take(MaxItems).SelectMany(ItemFailures));
    }

    private static IEnumerable<(string Path, string Rule)> ItemFailures(CustomFieldOrderItem item, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"items.{index}.");
        if (item.Id is null)
        {
            yield return (prefix + "id", "uuid");
        }

        if (item.Position is { HasValue: true, Value: null or < 0 })
        {
            yield return (prefix + "position", "integer");
        }

        if (item.TabKey.Value?.Length > MaxLayoutKey)
        {
            yield return (prefix + "tab_key", "max");
        }

        if (item.SectionKey.Value?.Length > MaxLayoutKey)
        {
            yield return (prefix + "section_key", "max");
        }
    }
}
