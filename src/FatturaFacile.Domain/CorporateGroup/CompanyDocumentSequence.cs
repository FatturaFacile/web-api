// <copyright file="CompanyDocumentSequence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CorporateGroup;

/// <summary>The counter a company keeps for a document series and a year (table "company_document_sequences").</summary>
public sealed class CompanyDocumentSequence : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The digits of the progressive number.</summary>
    public const int Padding = 5;

    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the company.</summary>
    public Guid CompanyId { get; set; }

    /// <summary>Gets or sets the series.</summary>
    public string SeriesCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the year.</summary>
    public int Year { get; set; }

    /// <summary>Gets or sets the last number given.</summary>
    public int LastNumber { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
