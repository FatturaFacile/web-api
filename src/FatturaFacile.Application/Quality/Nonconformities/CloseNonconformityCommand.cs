// <copyright file="CloseNonconformityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Closes a non-conformity.</summary>
public sealed record CloseNonconformityCommand : ICommand<NonconformityDto>, ITransactionalRequest
{
    /// <summary>Gets the non-conformity.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the closure notes.</summary>
    public Optional<string?> ClosureNotes { get; init; }
}
