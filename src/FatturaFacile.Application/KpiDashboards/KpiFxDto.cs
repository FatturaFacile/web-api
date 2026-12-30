// <copyright file="KpiFxDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The rates of the period.</summary>
/// <param name="Average">The rate of flow indicators.</param>
/// <param name="Closing">The rate of positions.</param>
public sealed record KpiFxDto(KpiFxRate Average, KpiFxRate Closing);
