// <copyright file="ListCompaniesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Platform.Companies;

/// <summary>
/// Lists the companies of the active tenant through the grid engine.
/// </summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListCompaniesQuery(GridRequest Grid) : IQuery<GridResult<CompanyDto>>;
