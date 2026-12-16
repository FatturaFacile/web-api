// <copyright file="SecurityMovement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>A movement to book on the securities ledger (Laravel "RecordSecurityTransactionCommand").</summary>
/// <param name="HoldingId">The position.</param>
/// <param name="Type">The type of movement, one of the security transaction types.</param>
/// <param name="TradeDate">The trade date.</param>
/// <param name="Quantity">The quantity, for a purchase, a sale or a redemption.</param>
/// <param name="Price">The price, for a purchase, a sale, a redemption or a valuation.</param>
/// <param name="Amount">The gross amount, for a coupon.</param>
/// <param name="Fees">The fees.</param>
/// <param name="AccruedInterest">The accrued interest paid or received.</param>
/// <param name="WithholdingTax">The withholding tax of a coupon; absent applies the rule of the jurisdiction.</param>
/// <param name="Notes">The notes.</param>
public sealed record SecurityMovement(
    Guid HoldingId,
    string Type,
    DateOnly TradeDate,
    decimal? Quantity = null,
    decimal? Price = null,
    decimal? Amount = null,
    decimal Fees = 0m,
    decimal AccruedInterest = 0m,
    decimal? WithholdingTax = null,
    string? Notes = null);
