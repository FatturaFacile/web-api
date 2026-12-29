// <copyright file="ListMembershipsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Memberships;

/// <summary>Lists the memberships.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="YearId">Only this year.</param>
/// <param name="Status">Only this status.</param>
/// <param name="MemberId">Only this person.</param>
public sealed record ListMembershipsQuery(GridRequest Grid, Guid? YearId, string? Status, Guid? MemberId)
    : IRequest<GridResult<MembershipDto>>;
