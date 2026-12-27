// <copyright file="ScheduleCampaignCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Schedules a campaign.</summary>
/// <param name="Id">The campaign.</param>
/// <param name="Input">The time.</param>
public sealed record ScheduleCampaignCommand(Guid Id, ScheduleCampaignInput Input) : ICommand<CampaignDto>;
