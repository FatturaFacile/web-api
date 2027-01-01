// <copyright file="GetCrmCampaignRoiQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Reads the return of a campaign.</summary>
/// <param name="Id">The campaign.</param>
public sealed record GetCrmCampaignRoiQuery(Guid Id) : IQuery<CrmCampaignRoiDto>;
