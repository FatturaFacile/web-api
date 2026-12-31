// <copyright file="CustomFieldDefinition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CustomFields;

/// <summary>
/// One custom field of an entity of the company. Archiving (soft delete) hides the field, keeps the stored values and
/// keeps its key reserved.
/// </summary>
public sealed class CustomFieldDefinition : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The columns of a full row on the form grid.</summary>
    public const int FullWidth = 12;

    /// <summary>Gets the company (tenant) that owns the field.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the entity the field extends (see <see cref="CustomFieldEntities"/>).</summary>
    public string EntityType { get; set; } = string.Empty;

    /// <summary>Gets or sets the key the values are stored under.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>Gets or sets the label shown on the forms.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Gets or sets the data type (see <see cref="CustomFieldTypes"/>).</summary>
    public string Type { get; set; } = string.Empty;

    /// <summary>Gets or sets the type specific settings as a JSON object.</summary>
    public string? ConfigJson { get; set; }

    /// <summary>Gets or sets the default value as JSON.</summary>
    public string? DefaultValueJson { get; set; }

    /// <summary>Gets or sets a value indicating whether a value is mandatory.</summary>
    public bool IsRequired { get; set; }

    /// <summary>Gets or sets the rule that makes the value mandatory, as JSON.</summary>
    public string? RequiredRuleJson { get; set; }

    /// <summary>Gets or sets the rule that shows the field, as JSON.</summary>
    public string? VisibilityRuleJson { get; set; }

    /// <summary>Gets or sets the tab of the form.</summary>
    public string? TabKey { get; set; }

    /// <summary>Gets or sets the section of the tab.</summary>
    public string? SectionKey { get; set; }

    /// <summary>Gets or sets the order among the fields of the entity.</summary>
    public int Position { get; set; }

    /// <summary>Gets or sets the width on the 12 column grid.</summary>
    public int GridSpan { get; set; } = FullWidth;

    /// <summary>Gets or sets a value indicating whether the field is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether lists show the field.</summary>
    public bool ShowInGrid { get; set; }

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
