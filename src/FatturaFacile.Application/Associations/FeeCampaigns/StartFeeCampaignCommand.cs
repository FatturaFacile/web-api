// <copyright file="StartFeeCampaignCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Runs a draft campaign.</summary>
/// <param name="Id">The campaign.</param>
public sealed record StartFeeCampaignCommand(Guid Id) : IRequest<FeeCampaignDto>;
