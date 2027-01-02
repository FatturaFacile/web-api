// <copyright file="CrmCampaignMembersAddedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>The outcome of adding members.</summary>
/// <param name="Added">The members added.</param>
/// <param name="AlreadyMembers">The subjects that were members already.</param>
/// <param name="Member">The membership, when one contact or lead was added.</param>
public sealed record CrmCampaignMembersAddedDto(int Added, int AlreadyMembers, CrmCampaignMemberDto? Member);
