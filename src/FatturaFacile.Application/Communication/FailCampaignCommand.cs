// <copyright file="FailCampaignCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Communication;

/// <summary>Marks a scheduled campaign that can never be sent as failed.</summary>
/// <param name="Id">The campaign.</param>
public sealed record FailCampaignCommand(Guid Id) : IRequest<bool>;
