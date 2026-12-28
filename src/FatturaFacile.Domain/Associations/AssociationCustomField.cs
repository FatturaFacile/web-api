// <copyright file="AssociationCustomField.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>An additional field of the member registry ("assoc_custom_fields").</summary>
public sealed class AssociationCustomField : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the label.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Gets or sets the value type ("text", "number", "date", "boolean", "select").</summary>
    public string Type { get; set; } = "text";

    /// <summary>Gets or sets the JSON array of the choices of a select field.</summary>
    public string? OptionsJson { get; set; }

    /// <summary>Gets or sets a value indicating whether a value is mandatory.</summary>
    public bool IsRequired { get; set; }

    /// <summary>Gets or sets a value indicating whether the field is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the display order.</summary>
    public int SortOrder { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
