// <copyright file="RetryFeeCampaignCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.FeeCampaigns;

/// <summary>Charges again the members whose fee failed or was not reached.</summary>
/// <param name="Id">The campaign.</param>
public sealed record RetryFeeCampaignCommand(Guid Id) : IRequest<FeeCampaignDto>;
