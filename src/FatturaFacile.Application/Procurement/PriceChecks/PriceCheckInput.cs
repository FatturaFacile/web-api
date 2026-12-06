// <copyright file="PriceCheckInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.PriceChecks;

/// <summary>
/// The request of a price check (Laravel "PurchasePriceCheckController" inline validation).
/// </summary>
public sealed record PriceCheckInput
{
    /// <summary>
    /// Gets the order to compare with.
    /// </summary>
    public Guid? PurchaseOrderId { get; init; }

    /// <summary>
    /// Gets the supplier invoice whose lines are compared; required when no lines are given.
    /// </summary>
    public Guid? PassiveInvoiceId { get; init; }

    /// <summary>
    /// Gets the day the list prices must be valid on (the invoice day, or today, by default).
    /// </summary>
    public DateOnly? Date { get; init; }

    /// <summary>
    /// Gets the tolerance in percent (0 by default).
    /// </summary>
    public decimal? TolerancePercent { get; init; }

    /// <summary>
    /// Gets the lines to compare.
    /// </summary>
    public IReadOnlyList<PriceCheckLineInput>? Lines { get; init; }
}
