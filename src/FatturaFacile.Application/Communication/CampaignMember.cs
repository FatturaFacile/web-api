// <copyright file="CampaignMember.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Communication;

/// <summary>A member of the audience of a campaign.</summary>
/// <param name="Contact">The contact.</param>
/// <param name="Address">The address on the channel.</param>
/// <param name="SuppressionReason">Why nothing may be sent, or null.</param>
public sealed record CampaignMember(Contact Contact, string? Address, string? SuppressionReason);
