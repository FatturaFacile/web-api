// <copyright file="ListRcaAnalysesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Lists the analyses of a non-conformity.</summary>
/// <param name="NonconformityId">The non-conformity.</param>
/// <param name="Method">The method filter.</param>
public sealed record ListRcaAnalysesQuery(Guid NonconformityId, string? Method) : IRequest<IReadOnlyList<RcaAnalysisDto>>;
