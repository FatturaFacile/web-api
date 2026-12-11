// <copyright file="ConfigureSubscriptionIndexationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Sets, changes or removes the indexation clause of a subscription: the index, the share of the variation applied, the maximum
/// increase, the base month of the index and the first indexation day (one year after the start by default). A null index removes the
/// clause.
/// </summary>
/// <param name="SubscriptionId">The subscription.</param>
public sealed record ConfigureSubscriptionIndexationCommand(Guid SubscriptionId) : ICommand<IndexationClauseDto>, ITransactionalRequest
{
    /// <summary>Gets the index: istat_foi, lik, or null to remove the clause (the field must be sent).</summary>
    public Optional<string?> IndexationType { get; init; }

    /// <summary>Gets the share of the variation applied, in percent (100 when omitted).</summary>
    public Optional<decimal?> IndexationRatioPct { get; init; }

    /// <summary>Gets the maximum increase of one adjustment, in percent.</summary>
    public Optional<decimal?> IndexationCapPct { get; init; }

    /// <summary>Gets the month the index is measured from, as "yyyy-MM" (the start month when omitted).</summary>
    public Optional<string?> IndexationBaseMonth { get; init; }

    /// <summary>Gets the first indexation day (one year after the start when omitted).</summary>
    public Optional<DateOnly?> NextIndexationDate { get; init; }
}
