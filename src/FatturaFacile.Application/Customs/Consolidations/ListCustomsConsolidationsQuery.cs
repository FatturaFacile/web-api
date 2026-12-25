// <copyright file="ListCustomsConsolidationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Customs.Consolidations;

/// <summary>Lists the consolidations with their dossiers, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomsConsolidationsQuery(GridRequest Grid) : IQuery<GridResult<CustomsConsolidationDto>>;
