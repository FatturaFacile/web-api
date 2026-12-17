// <copyright file="GetNonconformityQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Reads a non-conformity with its actions and timeline.</summary>
public sealed record GetNonconformityQuery : IRequest<NonconformityDto>
{
    /// <summary>Gets the non-conformity.</summary>
    public Guid Id { get; init; }
}
