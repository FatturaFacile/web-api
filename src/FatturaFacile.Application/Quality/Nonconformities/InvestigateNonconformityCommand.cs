// <copyright file="InvestigateNonconformityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Starts the investigation of an open non-conformity.</summary>
public sealed record InvestigateNonconformityCommand : ICommand<NonconformityDto>, ITransactionalRequest
{
    /// <summary>Gets the non-conformity.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the owner.</summary>
    public Optional<Guid?> OwnerId { get; init; }
}
