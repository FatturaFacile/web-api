// <copyright file="RunDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>An allocation run.</summary>
public record RunDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string RunCode { get; init; } = string.Empty;

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the period kind.</summary>
    public string PeriodKind { get; init; } = string.Empty;

    /// <summary>Gets the run type.</summary>
    public string RunType { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the agreements.</summary>
    public IReadOnlyList<Guid>? AgreementIds { get; init; }

    /// <summary>Gets the provider entity.</summary>
    public Guid ProviderTenantId { get; init; }

    /// <summary>Gets the collected costs.</summary>
    public string TotalRawCosts { get; init; } = string.Empty;

    /// <summary>Gets the excluded shareholder costs.</summary>
    public string ExcludedShareholderCosts { get; init; } = string.Empty;

    /// <summary>Gets the costs recharged without mark-up.</summary>
    public string PassthroughCosts { get; init; } = string.Empty;

    /// <summary>Gets the base of the mark-up.</summary>
    public string EligibleCostBase { get; init; } = string.Empty;

    /// <summary>Gets the mark-up.</summary>
    public string AppliedMarkupAmount { get; init; } = string.Empty;

    /// <summary>Gets the amount to invoice.</summary>
    public string TotalRechargeAmount { get; init; } = string.Empty;

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the exchange rate.</summary>
    public string ExchangeRate { get; init; } = string.Empty;

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }

    /// <summary>Gets why the run was reversed.</summary>
    public string? ReversalReason { get; init; }

    /// <summary>Gets who approved the run.</summary>
    public Guid? ApprovedBy { get; init; }

    /// <summary>Gets when the run was approved.</summary>
    public DateTime? ApprovedAt { get; init; }

    /// <summary>Gets when the run was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
