// <copyright file="UpdateNonconformityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Changes an open non-conformity.</summary>
public sealed record UpdateNonconformityCommand : NonconformityFields, ICommand<NonconformityDto>, ITransactionalRequest
{
    /// <summary>Gets the non-conformity.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the root cause.</summary>
    public Optional<string?> RootCause { get; init; }
}
