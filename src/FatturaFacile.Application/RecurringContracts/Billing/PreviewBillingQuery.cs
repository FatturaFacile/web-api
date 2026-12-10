// <copyright file="PreviewBillingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// Previews the contracts that are due for billing (Laravel "RecurringBillingRunController::preview"); nothing is changed.
/// </summary>
/// <param name="CutoffDate">The day up to which contracts are due ("yyyy-MM-dd"), or null for today.</param>
public sealed record PreviewBillingQuery(string? CutoffDate) : IQuery<BillingPreviewDto>;
