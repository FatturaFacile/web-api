// <copyright file="KpiFxAppliedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The rate applied to a money widget.</summary>
/// <param name="Kind">"average" or "closing".</param>
/// <param name="Rate">The rate.</param>
/// <param name="Available">Whether a published rate was found.</param>
public sealed record KpiFxAppliedDto(string Kind, decimal Rate, bool Available);
