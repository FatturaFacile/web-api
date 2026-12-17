// <copyright file="CreateNonconformityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Raises a non-conformity.</summary>
public sealed record CreateNonconformityCommand : NonconformityFields, ICommand<NonconformityDto>, ITransactionalRequest
{
    /// <summary>Gets the source.</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the day it was detected.</summary>
    public Optional<DateOnly?> DetectedAt { get; init; }

    /// <summary>Gets the manufacturing non-conformance it references.</summary>
    public Optional<Guid?> MfgNonConformanceId { get; init; }
}
