// <copyright file="CreateCampaignCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Creates a draft campaign.</summary>
/// <param name="Input">The campaign.</param>
public sealed record CreateCampaignCommand(CampaignInput Input) : ICommand<CampaignDto>;
