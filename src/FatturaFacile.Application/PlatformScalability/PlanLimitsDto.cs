// <copyright file="PlanLimitsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The limits of the plan and the usage.</summary>
/// <param name="Limits">The limits.</param>
/// <param name="Usage">The usage.</param>
public sealed record PlanLimitsDto(PlanLimits Limits, TaskUsageDto Usage);
