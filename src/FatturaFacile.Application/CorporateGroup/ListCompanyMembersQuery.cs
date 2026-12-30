// <copyright file="ListCompanyMembersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Lists the members of a company.</summary>
/// <param name="CompanyId">The company.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCompanyMembersQuery(Guid CompanyId, GridRequest Grid) : IQuery<GridResult<CompanyMemberDto>>;
