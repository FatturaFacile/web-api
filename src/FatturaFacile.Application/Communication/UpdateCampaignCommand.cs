// <copyright file="UpdateCampaignCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Changes a draft or scheduled campaign.</summary>
/// <param name="Id">The campaign.</param>
/// <param name="Input">The sent members.</param>
public sealed record UpdateCampaignCommand(Guid Id, CampaignInput Input) : ICommand<CampaignDto>;
