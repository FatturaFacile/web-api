// <copyright file="ListMergeAuditsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.MasterData;

/// <summary>Lists the merge history.</summary>
/// <param name="Grid">The paging.</param>
/// <param name="SurvivorPartnerId">The kept partner.</param>
/// <param name="AbsorbedPartnerId">The archived partner.</param>
public sealed record ListMergeAuditsQuery(GridRequest Grid, Guid? SurvivorPartnerId, Guid? AbsorbedPartnerId)
    : IRequest<GridPagedResult<MergeAuditDto>>;
