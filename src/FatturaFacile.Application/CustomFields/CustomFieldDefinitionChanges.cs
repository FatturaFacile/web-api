// <copyright file="CustomFieldDefinitionChanges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CustomFields;

namespace FatturaFacile.Application.CustomFields;

/// <summary>Copies the changeable fields of a request onto a definition; entity, key and type are fixed at creation.</summary>
public static class CustomFieldDefinitionChanges
{
    /// <summary>Applies the fields present in the request.</summary>
    /// <param name="definition">The definition.</param>
    /// <param name="input">The request.</param>
    public static void Apply(CustomFieldDefinition definition, CustomFieldDefinitionInput input)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(input);
        definition.Label = input.Label.Value ?? definition.Label;
        if (input.Config.HasValue)
        {
            definition.ConfigJson = CustomFieldJson.WriteObject(input.Config.Value);
        }

        if (input.DefaultValue.HasValue)
        {
            definition.DefaultValueJson = CustomFieldJson.Write(input.DefaultValue.Value);
        }

        if (input.RequiredRule.HasValue)
        {
            definition.RequiredRuleJson = CustomFieldJson.WriteObject(input.RequiredRule.Value);
        }

        if (input.VisibilityRule.HasValue)
        {
            definition.VisibilityRuleJson = CustomFieldJson.WriteObject(input.VisibilityRule.Value);
        }

        if (input.TabKey.HasValue)
        {
            definition.TabKey = input.TabKey.Value;
        }

        if (input.SectionKey.HasValue)
        {
            definition.SectionKey = input.SectionKey.Value;
        }

        definition.IsRequired = input.IsRequired.Value ?? definition.IsRequired;
        definition.Position = input.Position.Value ?? definition.Position;
        definition.GridSpan = input.GridSpan.Value ?? definition.GridSpan;
        definition.IsActive = input.IsActive.Value ?? definition.IsActive;
        definition.ShowInGrid = input.ShowInGrid.Value ?? definition.ShowInGrid;
    }
}
