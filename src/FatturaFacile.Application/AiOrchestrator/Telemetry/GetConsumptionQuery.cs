// <copyright file="GetConsumptionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.AiOrchestrator.Telemetry;

/// <summary>
/// Reads the consumption and the cost of the AI calls of the company (Laravel "GetTenantAiTokenConsumptionAndCostQuery").
/// </summary>
public sealed record GetConsumptionQuery : IRequest<ConsumptionDto>
{
    /// <summary>Gets the first day; the first of the month when none is sent.</summary>
    public Optional<DateOnly?> From { get; init; }

    /// <summary>Gets the last day; today when none is sent.</summary>
    public Optional<DateOnly?> To { get; init; }
}
