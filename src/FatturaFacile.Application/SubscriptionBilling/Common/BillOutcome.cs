// <copyright file="BillOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// What the billing of a subscription produced: the periods it invoiced and, when it stopped on a failure, the error.
/// </summary>
/// <param name="Schedules">The periods invoiced, oldest first.</param>
/// <param name="Error">The error that stopped the billing, or <see langword="null"/>.</param>
public sealed record BillOutcome(IReadOnlyList<InvoiceSchedule> Schedules, string? Error);
