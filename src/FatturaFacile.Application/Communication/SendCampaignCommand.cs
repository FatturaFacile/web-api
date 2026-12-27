// <copyright file="SendCampaignCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Sends a campaign now.</summary>
/// <param name="Id">The campaign.</param>
public sealed record SendCampaignCommand(Guid Id) : ICommand<CampaignDto>;
