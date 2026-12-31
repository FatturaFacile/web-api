// <copyright file="AssociationLegalParameter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A yearly legal threshold or rate, with its source ("assoc_legal_parameters").</summary>
public sealed class AssociationLegalParameter : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the parameter code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the value as a decimal text.</summary>
    public string Value { get; set; } = string.Empty;

    /// <summary>Gets or sets the legal source.</summary>
    public string? SourceReference { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
