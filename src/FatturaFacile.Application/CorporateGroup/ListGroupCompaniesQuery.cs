// <copyright file="ListGroupCompaniesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Platform.Companies;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Lists the companies the user reaches.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListGroupCompaniesQuery(GridRequest Grid) : IQuery<GridResult<CompanyDto>>;
