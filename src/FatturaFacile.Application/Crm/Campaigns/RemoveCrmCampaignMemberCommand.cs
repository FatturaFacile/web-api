// <copyright file="RemoveCrmCampaignMemberCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Removes a member from a campaign.</summary>
/// <param name="CampaignId">The campaign.</param>
/// <param name="MemberId">The member.</param>
public sealed record RemoveCrmCampaignMemberCommand(Guid CampaignId, Guid MemberId) : ICommand<Unit>;
