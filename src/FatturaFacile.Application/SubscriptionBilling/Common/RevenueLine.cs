// <copyright file="RevenueLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A line of an invoice or credit note that becomes a performance obligation.
/// </summary>
/// <param name="Description">The description.</param>
/// <param name="Amount">The net amount, negative for a credit.</param>
/// <param name="PointInTime">Whether the revenue is recognized at once (a setup fee, usage billed in arrears) and not over the period.</param>
/// <param name="Start">The first day of the service.</param>
/// <param name="End">The last day of the service.</param>
public sealed record RevenueLine(string Description, decimal Amount, bool PointInTime, DateOnly Start, DateOnly End);
