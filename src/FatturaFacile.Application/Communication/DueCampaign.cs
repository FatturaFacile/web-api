// <copyright file="DueCampaign.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Communication;

/// <summary>A campaign to start.</summary>
/// <param name="TenantId">The company.</param>
/// <param name="CampaignId">The campaign.</param>
public sealed record DueCampaign(Guid TenantId, Guid CampaignId);
