// <copyright file="GetNcrQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>One NCR.</summary>
/// <param name="Id">The NCR.</param>
public sealed record GetNcrQuery(Guid Id) : IRequest<NcrDto>;
