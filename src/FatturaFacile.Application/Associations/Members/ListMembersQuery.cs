// <copyright file="ListMembersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Lists the people of the registry.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filters.</param>
public sealed record ListMembersQuery(GridRequest Grid, MemberFilter Filter) : IRequest<GridResult<MemberDto>>;
