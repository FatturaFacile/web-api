// <copyright file="GenerateNoticesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>
/// Generates the notices of the selected groups of the proposal, optionally posting the interest and fees to the customer ledger and
/// dispatching the notices in a batch.
/// </summary>
public sealed record GenerateNoticesCommand : ICommand<GenerateNoticesResultDto>, ITransactionalRequest
{
    /// <summary>Gets the groups, at least one and at most 500.</summary>
    public Optional<IReadOnlyList<NoticeGroupFields>?> Groups { get; init; }

    /// <summary>Gets the date of issue; today by default.</summary>
    public Optional<DateOnly?> AsOf { get; init; }

    /// <summary>Gets the channel.</summary>
    public Optional<string?> Channel { get; init; }

    /// <summary>Gets the language; the document language of the customer by default.</summary>
    public Optional<string?> Locale { get; init; }

    /// <summary>Gets a value indicating whether the interest and fees are posted to the customer ledger.</summary>
    public Optional<bool?> PostCharges { get; init; }

    /// <summary>Gets a value indicating whether the notices are sent at once in a batch.</summary>
    public Optional<bool?> Dispatch { get; init; }
}
