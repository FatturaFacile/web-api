// <copyright file="RecordTransactionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>Records a movement of the securities ledger: a purchase, a sale, a coupon, a redemption or a year-end valuation.</summary>
public sealed record RecordTransactionCommand : ICommand<RecordTransactionResultDto>, ITransactionalRequest
{
    /// <summary>Gets the position.</summary>
    public Guid HoldingId { get; init; }

    /// <summary>Gets the type of movement.</summary>
    public Optional<string?> TransactionType { get; init; }

    /// <summary>Gets the trade date.</summary>
    public Optional<DateOnly?> TradeDate { get; init; }

    /// <summary>Gets the quantity, required for a purchase and a sale.</summary>
    public Optional<decimal?> Quantity { get; init; }

    /// <summary>Gets the price, required for a purchase, a sale and a year-end valuation.</summary>
    public Optional<decimal?> Price { get; init; }

    /// <summary>Gets the gross amount, required for a coupon.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the fees.</summary>
    public Optional<decimal?> Fees { get; init; }

    /// <summary>Gets the accrued interest.</summary>
    public Optional<decimal?> AccruedInterest { get; init; }

    /// <summary>Gets the withholding tax of a coupon; absent applies the rule of the jurisdiction.</summary>
    public Optional<decimal?> WithholdingTax { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
