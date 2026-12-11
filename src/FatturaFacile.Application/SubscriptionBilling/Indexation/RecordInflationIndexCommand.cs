// <copyright file="RecordInflationIndexCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Records the value of an inflation index for a month, replacing the value already recorded for that month.
/// </summary>
public sealed record RecordInflationIndexCommand : ICommand<InflationIndexDto>, ITransactionalRequest
{
    /// <summary>Gets the index: istat_foi or lik.</summary>
    public Optional<string?> IndexType { get; init; }

    /// <summary>Gets the month, as "yyyy-MM".</summary>
    public Optional<string?> ReferenceMonth { get; init; }

    /// <summary>Gets the value, above zero.</summary>
    public Optional<decimal?> IndexValue { get; init; }

    /// <summary>Gets the base period of the series.</summary>
    public Optional<string?> BasePeriod { get; init; }

    /// <summary>Gets the source of the value.</summary>
    public Optional<string?> Source { get; init; }
}
