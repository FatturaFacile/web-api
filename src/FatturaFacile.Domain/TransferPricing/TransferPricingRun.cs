// <copyright file="TransferPricingRun.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TransferPricing;

/// <summary>One execution of the cost plus engine by the provider entity (table "tp_allocation_runs").</summary>
public sealed class TransferPricingRun : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the consolidation group.</summary>
    public Guid? GroupId { get; set; }

    /// <summary>Gets or sets the company of the provider.</summary>
    public Guid? ProviderCompanyId { get; set; }

    /// <summary>Gets or sets the provider entity.</summary>
    public Guid ProviderTenantId { get; set; }

    /// <summary>Gets or sets the code, unique per tenant.</summary>
    public string RunCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the first day of the period.</summary>
    public DateOnly PeriodStart { get; set; }

    /// <summary>Gets or sets the last day of the period.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the fiscal year of the period.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the period kind.</summary>
    public string PeriodKind { get; set; } = TransferPricingRunVocabulary.Monthly;

    /// <summary>Gets or sets the run type.</summary>
    public string RunType { get; set; } = TransferPricingRunVocabulary.Regular;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = TransferPricingRunVocabulary.Simulated;

    /// <summary>Gets or sets the agreements of the run.</summary>
    public IReadOnlyList<Guid>? AgreementIds { get; set; }

    /// <summary>Gets or sets the collected costs.</summary>
    public decimal TotalRawCosts { get; set; }

    /// <summary>Gets or sets the excluded shareholder costs.</summary>
    public decimal ExcludedShareholderCosts { get; set; }

    /// <summary>Gets or sets the costs recharged without mark-up.</summary>
    public decimal PassthroughCosts { get; set; }

    /// <summary>Gets or sets the base of the mark-up.</summary>
    public decimal EligibleCostBase { get; set; }

    /// <summary>Gets or sets the mark-up.</summary>
    public decimal AppliedMarkupAmount { get; set; }

    /// <summary>Gets or sets the amount to invoice.</summary>
    public decimal TotalRechargeAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "CHF";

    /// <summary>Gets or sets the rate that converts the costs to the run currency.</summary>
    public decimal ExchangeRate { get; set; } = 1m;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets why the run was reversed.</summary>
    public string? ReversalReason { get; set; }

    /// <summary>Gets or sets who approved the run.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when the run was approved.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets the concurrency version.</summary>
    public int Version { get; set; } = 1;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
