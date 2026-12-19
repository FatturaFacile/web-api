// <copyright file="ExpenseCardTransactionInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>A statement line of a corporate card as sent by the client.</summary>
/// <param name="ExternalId">The identifier of the line at the issuer.</param>
/// <param name="MerchantName">The merchant.</param>
/// <param name="TransactionDate">The day of the purchase.</param>
/// <param name="PostingDate">The day the issuer posted the purchase.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Currency">The currency; the one of the card when not sent.</param>
public sealed record ExpenseCardTransactionInput(string? ExternalId, string? MerchantName, DateOnly? TransactionDate, DateOnly? PostingDate, decimal? Amount, string? Currency);
