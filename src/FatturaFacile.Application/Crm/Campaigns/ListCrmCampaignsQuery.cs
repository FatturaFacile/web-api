// <copyright file="ListCrmCampaignsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Lists the campaigns, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListCrmCampaignsQuery(GridRequest Grid) : IQuery<GridResult<CrmCampaignDto>>;
