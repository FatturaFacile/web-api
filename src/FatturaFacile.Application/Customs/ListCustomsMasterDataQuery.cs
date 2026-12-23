// <copyright file="ListCustomsMasterDataQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Lists a customs code table: the rows of the company and the generic ones.</summary>
/// <param name="DataType">The code table of the URL.</param>
/// <param name="Search">The start of a code or a part of a name.</param>
/// <param name="ValidOn">Only the codes valid on this day.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomsMasterDataQuery(string DataType, string? Search, DateOnly? ValidOn, GridRequest Grid)
    : IRequest<GridResult<CustomsMasterRecordDto>>;
