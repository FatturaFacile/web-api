// <copyright file="FxLegCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Accounting;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>The safe harbour check of one leg of a pool participant.</summary>
/// <param name="Verdict">The verdict.</param>
/// <param name="Direction">The direction seen from the Swiss company, or <see langword="null"/> without a Swiss company.</param>
/// <param name="SwissParty">The Swiss party: "participant", "holding" or "none".</param>
public sealed record FxLegCheck(FxSafeHarbourVerdict Verdict, string? Direction, string SwissParty);
