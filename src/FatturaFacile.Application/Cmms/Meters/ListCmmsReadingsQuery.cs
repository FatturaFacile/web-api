// <copyright file="ListCmmsReadingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Cmms.Meters;

/// <summary>Lists the meter readings of an asset, newest first.</summary>
/// <param name="AssetId">The asset.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCmmsReadingsQuery(Guid AssetId, GridRequest Grid) : IRequest<GridResult<CmmsReadingDto>>;
