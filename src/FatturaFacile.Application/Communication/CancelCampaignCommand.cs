// <copyright file="CancelCampaignCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Communication;

/// <summary>Cancels a draft or scheduled campaign.</summary>
/// <param name="Id">The campaign.</param>
public sealed record CancelCampaignCommand(Guid Id) : ICommand<CampaignDto>;
