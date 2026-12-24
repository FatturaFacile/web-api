// <copyright file="ListCustomsRetrievalRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Lists the retrieval runs, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomsRetrievalRunsQuery(GridRequest Grid) : IRequest<GridResult<CustomsRetrievalRunDto>>;
