// <copyright file="RunBillingPlansCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BillingPlans;

/// <summary>
/// Invoices every pending item of the active plans whose target date is on or before a date (Laravel "BillingPlanController@run").
/// </summary>
public sealed record RunBillingPlansCommand : ICommand<BillingPlanRunResultDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the last target date to invoice (required).
    /// </summary>
    public Optional<DateOnly?> UpToDate { get; init; }
}
