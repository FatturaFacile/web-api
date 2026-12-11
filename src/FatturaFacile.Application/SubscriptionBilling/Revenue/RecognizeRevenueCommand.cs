// <copyright file="RecognizeRevenueCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Revenue;

/// <summary>
/// Posts the deferred revenue due up to a day: one ledger entry per month (Dr deferred revenue, Cr revenue) for the slices of issued
/// documents. Running it again posts nothing twice; a month the ledger refuses is reported in the errors.
/// </summary>
public sealed record RecognizeRevenueCommand : ICommand<RecognitionResultDto>
{
    /// <summary>Gets the last day recognized (today when omitted, never in the future).</summary>
    public Optional<DateOnly?> PeriodDate { get; init; }
}
