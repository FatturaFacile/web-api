// <copyright file="GetCrmCampaignQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Reads a campaign.</summary>
/// <param name="Id">The campaign.</param>
public sealed record GetCrmCampaignQuery(Guid Id) : IQuery<CrmCampaignDto>;
