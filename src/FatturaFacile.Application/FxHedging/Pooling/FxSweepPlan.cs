// <copyright file="FxSweepPlan.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pooling;

/// <summary>The plan of a daily sweep.</summary>
/// <param name="Transfers">The transfer of every participant.</param>
/// <param name="NetToMaster">The net amount that reaches the master account.</param>
/// <param name="UpstreamTotal">The total paid up to the master account.</param>
/// <param name="DownstreamTotal">The total funded down to the participants.</param>
public sealed record FxSweepPlan(IReadOnlyList<FxSweepTransfer> Transfers, decimal NetToMaster, decimal UpstreamTotal, decimal DownstreamTotal);
