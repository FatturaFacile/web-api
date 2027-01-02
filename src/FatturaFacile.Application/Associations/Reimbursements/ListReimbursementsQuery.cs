// <copyright file="ListReimbursementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>Lists reimbursements, the latest expense first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Year">Only the expenses of this year.</param>
/// <param name="Status">Only this status.</param>
/// <param name="MemberId">Only this person.</param>
/// <param name="CampaignId">Only this campaign.</param>
/// <param name="ProjectId">Only this project.</param>
public sealed record ListReimbursementsQuery(GridRequest Grid, int? Year, string? Status, Guid? MemberId, Guid? CampaignId, Guid? ProjectId)
    : IRequest<GridResult<ReimbursementDto>>;
