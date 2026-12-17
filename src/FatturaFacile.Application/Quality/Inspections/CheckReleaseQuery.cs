// <copyright file="CheckReleaseQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Inspections;

/// <summary>Checks whether the inspections of a source document allow its release.</summary>
/// <param name="SourceType">The source kind.</param>
/// <param name="SourceId">The source.</param>
public sealed record CheckReleaseQuery(string? SourceType, Guid? SourceId) : IRequest<ReleaseCheckDto>;
