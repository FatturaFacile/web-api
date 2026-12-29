// <copyright file="ListMemberDirectoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Lists the member register with category, household, voting right and state of the dues.</summary>
/// <param name="Grid">The paging and sorting.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListMemberDirectoryQuery(GridRequest Grid, MemberDirectoryFilter Filter) : IRequest<GridResult<MemberDirectoryEntryDto>>;
