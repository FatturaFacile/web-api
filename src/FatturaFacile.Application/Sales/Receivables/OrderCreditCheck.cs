// <copyright file="OrderCreditCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The verdict of the credit check of an order.
/// </summary>
/// <param name="Approved">Whether the order may go on (false only when it must be put on hold).</param>
/// <param name="Status">The credit status to record on the order ("approved", "warning", "on_hold" or "not_checked").</param>
/// <param name="Reason">Why the check failed, or <see langword="null"/>.</param>
/// <param name="Exposure">The projected exposure with the order.</param>
/// <param name="Limit">The credit limit that applied.</param>
public sealed record OrderCreditCheck(bool Approved, string Status, string? Reason, decimal Exposure, decimal Limit);
