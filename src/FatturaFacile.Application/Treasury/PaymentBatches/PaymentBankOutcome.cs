// <copyright file="PaymentBankOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PaymentBatches;

/// <summary>
/// What the bank answered for an exported payment batch.
/// </summary>
/// <param name="BankReference">The reference of the bank: the message identification of its report, or the one the operator typed.</param>
/// <param name="StatusCode">The status code of the report ("MANUAL" for a confirmation typed by hand).</param>
/// <param name="ValueDate">The value date of the payments.</param>
/// <param name="PayloadJson">The answer, as JSON.</param>
public sealed record PaymentBankOutcome(string BankReference, string StatusCode, DateOnly ValueDate, string PayloadJson);
