// <copyright file="TieredCommission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The result of a progressive commission.
/// </summary>
/// <param name="Commission">The commission, rounded to cents.</param>
/// <param name="EffectiveRate">The commission as a percentage of the base, or <see langword="null"/> without a positive base.</param>
public readonly record struct TieredCommission(decimal Commission, decimal? EffectiveRate);
