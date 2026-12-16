// <copyright file="ListAbcCalculationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Lists the stored calculations, the latest first.</summary>
/// <param name="Grid">The paging.</param>
/// <param name="ProductFamily">The family filter.</param>
/// <param name="Eroding">The margin erosion filter.</param>
public sealed record ListAbcCalculationsQuery(GridRequest Grid, string? ProductFamily, bool? Eroding) : IQuery<GridResult<AbcCalculationDto>>;
