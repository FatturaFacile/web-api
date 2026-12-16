// <copyright file="RevaluationTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>The totals of a set of revalued lines.</summary>
/// <param name="TotalGain">The gains, positive.</param>
/// <param name="TotalLoss">The losses, as a positive amount.</param>
/// <param name="NetResult">The gains minus the losses.</param>
/// <param name="RecognisedGain">The gains recognised in the income statement.</param>
/// <param name="DeferredGain">The gains kept out of the income statement (provision or suppressed).</param>
/// <param name="ReserveAmount">The recognised net gain, which an Italian company keeps as a non-distributable reserve.</param>
public sealed record RevaluationTotals(decimal TotalGain, decimal TotalLoss, decimal NetResult, decimal RecognisedGain, decimal DeferredGain, decimal ReserveAmount);
