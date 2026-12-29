// <copyright file="ListFeeCampaignsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Lists the fee campaigns, newest year first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="FiscalYear">The year filter.</param>
public sealed record ListFeeCampaignsQuery(GridRequest Grid, int? FiscalYear) : IRequest<GridResult<FeeCampaignDto>>;
