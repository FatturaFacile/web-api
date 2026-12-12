// <copyright file="F24DelegationLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>A line of an F24 delegation, table "f24_delegation_lines" (Laravel "F24DelegationLine").</summary>
public sealed class F24DelegationLine : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the delegation.</summary>
    public Guid F24DelegationId { get; set; }

    /// <summary>Gets or sets the position in the delegation.</summary>
    public int Position { get; set; }

    /// <summary>Gets or sets the section.</summary>
    public string Section { get; set; } = string.Empty;

    /// <summary>Gets or sets the tributo or causale code.</summary>
    public string TaxCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the institution code.</summary>
    public string? InstitutionCode { get; set; }

    /// <summary>Gets or sets the reference number.</summary>
    public string? ReferenceNumber { get; set; }

    /// <summary>Gets or sets the installment.</summary>
    public string? Installment { get; set; }

    /// <summary>Gets or sets the reference period.</summary>
    public string? ReferencePeriod { get; set; }

    /// <summary>Gets or sets the end of the reference period.</summary>
    public string? ReferencePeriodTo { get; set; }

    /// <summary>Gets or sets the reference year.</summary>
    public string? ReferenceYear { get; set; }

    /// <summary>Gets or sets the debit.</summary>
    public decimal DebitAmount { get; set; }

    /// <summary>Gets or sets the credit.</summary>
    public decimal CreditAmount { get; set; }

    /// <summary>Gets or sets the kind of line.</summary>
    public string LineKind { get; set; } = F24LineKinds.Tax;

    /// <summary>Gets or sets the type of the record the line pays.</summary>
    public string? SourceType { get; set; }

    /// <summary>Gets or sets the record the line pays.</summary>
    public Guid? SourceId { get; set; }

    /// <summary>Gets or sets the IMU flags, as JSON.</summary>
    public string? ImuFlags { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
