// <copyright file="GetNonconformityReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Builds the printable report of a non-conformity.</summary>
public sealed record GetNonconformityReportQuery : IRequest<NonconformityReportDto>
{
    /// <summary>Gets the non-conformity.</summary>
    public Guid Id { get; init; }
}
