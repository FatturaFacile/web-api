// <copyright file="TransitionNonconformityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Moves a non-conformity along the workflow.</summary>
public sealed record TransitionNonconformityCommand : ICommand<NonconformityDto>, ITransactionalRequest
{
    /// <summary>Gets the non-conformity.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the target status.</summary>
    public Optional<string?> To { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
