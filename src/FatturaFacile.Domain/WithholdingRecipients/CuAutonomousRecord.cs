// <copyright file="CuAutonomousRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.WithholdingRecipients;

/// <summary>The annual totals of the compensations paid to one recipient: Certificazione Unica or AVS and source tax statement.</summary>
public sealed class CuAutonomousRecord : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the recipient.</summary>
    public Guid RecipientProfileId { get; set; }

    /// <summary>Gets or sets the tax year.</summary>
    public int TaxYear { get; set; }

    /// <summary>Gets or sets the kind, one of <see cref="CuReturnTypes"/>.</summary>
    public string ReturnType { get; set; } = CuReturnTypes.Cu;

    /// <summary>Gets or sets the CU causal; empty for Swiss recipients.</summary>
    public string? Causal { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the gross amount paid.</summary>
    public decimal GrossTotal { get; set; }

    /// <summary>Gets or sets the sums not subject to withholding.</summary>
    public decimal NonTaxableTotal { get; set; }

    /// <summary>Gets or sets the code of the sums not subject to withholding.</summary>
    public string? NonTaxableCode { get; set; }

    /// <summary>Gets or sets the taxable base.</summary>
    public decimal TaxableTotal { get; set; }

    /// <summary>Gets or sets the withholding applied.</summary>
    public decimal WithholdingTotal { get; set; }

    /// <summary>Gets or sets the INPS share of the recipient.</summary>
    public decimal InpsWorkerTotal { get; set; }

    /// <summary>Gets or sets the INPS share of the company.</summary>
    public decimal InpsCompanyTotal { get; set; }

    /// <summary>Gets or sets the Enasarco share of the agent.</summary>
    public decimal EnasarcoTotal { get; set; }

    /// <summary>Gets or sets the AVS contributions of both sides.</summary>
    public decimal AvsTotal { get; set; }

    /// <summary>Gets or sets the Swiss source tax.</summary>
    public decimal SourceTaxTotal { get; set; }

    /// <summary>Gets or sets the number of compensations aggregated.</summary>
    public int SettlementCount { get; set; }

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = "generated";

    /// <summary>Gets or sets when the record was last generated.</summary>
    public DateTime GeneratedAt { get; set; }

    /// <summary>Gets or sets the detail of the record, as JSON.</summary>
    public string? Payload { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
