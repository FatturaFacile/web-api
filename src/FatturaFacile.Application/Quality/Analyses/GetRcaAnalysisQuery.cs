// <copyright file="GetRcaAnalysisQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Reads an analysis.</summary>
/// <param name="Id">The analysis.</param>
public sealed record GetRcaAnalysisQuery(Guid Id) : IRequest<RcaAnalysisDto>;
