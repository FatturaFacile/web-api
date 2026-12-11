// <copyright file="FinalSettlementOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// What a caller states for the final settlement invoice: everything else comes from the chain.
/// </summary>
/// <param name="Date">The date of the invoice; today on the calendar of the company when omitted.</param>
/// <param name="DueDate">The due date; thirty days after the date when omitted.</param>
/// <param name="PaymentMethod">The payment method code.</param>
/// <param name="ImputeDepositIds">The held earnest money to impute to the price first.</param>
public sealed record FinalSettlementOptions(DateOnly? Date, DateOnly? DueDate, string? PaymentMethod, IReadOnlyList<Guid> ImputeDepositIds);
