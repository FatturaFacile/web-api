// <copyright file="DepositReceiptRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The receipt of a deposit to issue.
/// </summary>
/// <param name="DepositType">The kind of deposit.</param>
/// <param name="Amount">The amount.</param>
/// <param name="IssueDate">The date of the receipt; the payment date, else today, when omitted.</param>
/// <param name="PaymentDate">The day the money came in; when given the deposit is held at once.</param>
/// <param name="PaymentAccount">The account the money moves on, "bank" or "cash".</param>
/// <param name="Notes">The notes.</param>
public sealed record DepositReceiptRequest(string DepositType, decimal Amount, DateOnly? IssueDate, DateOnly? PaymentDate, string? PaymentAccount, string? Notes);
