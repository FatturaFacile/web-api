// <copyright file="ConsumptionPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Telemetry;

/// <summary>
/// The period of a consumption report.
/// </summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record ConsumptionPeriodDto(string From, string To);
