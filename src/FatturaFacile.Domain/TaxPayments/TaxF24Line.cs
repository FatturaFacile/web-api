// <copyright file="TaxF24Line.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>A line of a tax payment F24 delegation ("tpc_f24_lines").</summary>
public sealed class TaxF24Line : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the delegation.</summary>
    public Guid DelegationId { get; set; }

    /// <summary>Gets or sets the section, see <see cref="TaxF24Sections"/>.</summary>
    public string Section { get; set; } = string.Empty;

    /// <summary>Gets or sets the codice tributo.</summary>
    public string TaxCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the office or municipality code.</summary>
    public string? EntityCode { get; set; }

    /// <summary>Gets or sets the instalment, month or region.</summary>
    public string? Installment { get; set; }

    /// <summary>Gets or sets the registration or reference number.</summary>
    public string? ReferenceNumber { get; set; }

    /// <summary>Gets or sets the reference year.</summary>
    public string? ReferenceYear { get; set; }

    /// <summary>Gets or sets the amount paid.</summary>
    public decimal DebitAmount { get; set; }

    /// <summary>Gets or sets the amount offset.</summary>
    public decimal CreditAmount { get; set; }

    /// <summary>Gets or sets the origin of the line.</summary>
    public string Source { get; set; } = "manual";

    /// <summary>Gets or sets the record the line comes from.</summary>
    public Guid? SourceId { get; set; }

    /// <summary>Gets or sets the credit of the drawer used by the line.</summary>
    public Guid? TaxCreditId { get; set; }

    /// <summary>Gets or sets the ravvedimento calculation of the line.</summary>
    public Guid? RavvedimentoReferenceId { get; set; }

    /// <summary>Gets or sets the order of the line.</summary>
    public int Position { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
