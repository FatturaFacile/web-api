// <copyright file="DossierFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>The module filters of the protest cases.</summary>
/// <param name="Kind">The kind.</param>
/// <param name="RecoveryStatus">The recovery status.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="EffectId">The effect.</param>
public sealed record DossierFilters(string? Kind, string? RecoveryStatus, string? CustomerId, string? EffectId);
