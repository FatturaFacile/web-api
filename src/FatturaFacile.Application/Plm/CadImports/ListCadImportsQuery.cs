// <copyright file="ListCadImportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>Lists the import sessions, the latest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListCadImportsQuery(GridRequest Grid) : IQuery<GridResult<CadImportDto>>;
