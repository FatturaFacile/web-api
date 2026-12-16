// <copyright file="ExposureRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>The exposure of a currency in a month, or its total.</summary>
public sealed record ExposureRowDto
{
    /// <summary>Gets the month (yyyy-MM), or "total".</summary>
    public string Month { get; init; } = string.Empty;

    /// <summary>Gets the bank balances.</summary>
    public decimal BankBalance { get; init; }

    /// <summary>Gets the open customer invoices.</summary>
    public decimal Receivables { get; init; }

    /// <summary>Gets the part of the confirmed sales orders not yet invoiced.</summary>
    public decimal SalesOrders { get; init; }

    /// <summary>Gets the open supplier invoices.</summary>
    public decimal Payables { get; init; }

    /// <summary>Gets the part of the open purchase orders not yet invoiced.</summary>
    public decimal PurchaseOrders { get; init; }

    /// <summary>Gets the net exposure: bank, receivables and sales orders less payables and purchase orders.</summary>
    public decimal NetExposure { get; init; }

    /// <summary>Gets the signed position of the active hedges.</summary>
    public decimal ForwardCoverage { get; init; }

    /// <summary>Gets the exposure left after the hedges.</summary>
    public decimal UncoveredExposure { get; init; }

    /// <summary>Gets the part of the net exposure offset by a hedge of the opposite sign, in percent.</summary>
    public decimal? HedgeRatio { get; init; }

    /// <summary>Gets the status against the policy: no_exposure, under_hedged, within_policy, over_hedged or reporting_currency.</summary>
    public string Status { get; init; } = FxExposureStatuses.NoExposure;
}
