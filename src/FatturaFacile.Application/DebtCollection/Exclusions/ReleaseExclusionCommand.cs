// <copyright file="ReleaseExclusionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Exclusions;

/// <summary>Lifts an exclusion, with a note.</summary>
public sealed record ReleaseExclusionCommand : ICommand<ExclusionDto>, ITransactionalRequest
{
    /// <summary>Gets the exclusion.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the note that says why the exclusion is lifted.</summary>
    public Optional<string?> Note { get; init; }
}
