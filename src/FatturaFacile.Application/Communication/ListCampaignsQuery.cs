// <copyright file="ListCampaignsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Lists the campaigns, latest first.</summary>
/// <param name="Grid">The grid part.</param>
/// <param name="Status">Only in this state.</param>
/// <param name="Channel">Only of this channel.</param>
public sealed record ListCampaignsQuery(GridRequest Grid, string? Status, string? Channel) : IRequest<GridResult<CampaignDto>>;
