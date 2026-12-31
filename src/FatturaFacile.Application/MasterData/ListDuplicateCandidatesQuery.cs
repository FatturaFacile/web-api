// <copyright file="ListDuplicateCandidatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Lists the deduplication queue.</summary>
/// <param name="Grid">The paging.</param>
/// <param name="ResolutionAction">The state.</param>
/// <param name="Source">The origin.</param>
/// <param name="MinScore">The lowest similarity.</param>
/// <param name="PartnerId">A partner involved.</param>
public sealed record ListDuplicateCandidatesQuery(GridRequest Grid, string? ResolutionAction, string? Source, int? MinScore, Guid? PartnerId)
    : IRequest<GridPagedResult<DuplicateCandidateDto>>;
