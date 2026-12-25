// <copyright file="ListCompanyBranchesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Lists the branches in scope, the headquarters first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Search">A part of the code, name or city.</param>
/// <param name="IsActive">Only active or inactive branches.</param>
/// <param name="BranchType">Only this branch type code.</param>
public sealed record ListCompanyBranchesQuery(GridRequest Grid, string? Search, bool? IsActive, string? BranchType) : IQuery<GridResult<CompanyBranchDto>>;
