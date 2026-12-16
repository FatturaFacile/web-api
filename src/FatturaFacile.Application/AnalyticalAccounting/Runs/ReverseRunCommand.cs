// <copyright file="ReverseRunCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>Reverses a consolidated run: every entry it posted is mirrored by a compensating entry and the period is unlocked.</summary>
public sealed record ReverseRunCommand : ICommand<RunDto>, ITransactionalRequest
{
    /// <summary>Gets the consolidated run.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason (up to 255 characters); it becomes the description of the compensating entries.</summary>
    public Optional<string?> Reason { get; init; }
}
