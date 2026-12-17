// <copyright file="GetNonconformityTimelineQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Reads the activity timeline of a non-conformity.</summary>
public sealed record GetNonconformityTimelineQuery : IRequest<IReadOnlyList<NonconformityEventDto>>
{
    /// <summary>Gets the non-conformity.</summary>
    public Guid Id { get; init; }
}
