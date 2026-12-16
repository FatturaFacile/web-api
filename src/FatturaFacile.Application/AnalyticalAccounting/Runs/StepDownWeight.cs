// <copyright file="StepDownWeight.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>The weight of a receiving center in a step: a fixed percentage or the value of the driver.</summary>
/// <param name="CenterId">The receiving center.</param>
/// <param name="Weight">The weight, with 4 decimals.</param>
public sealed record StepDownWeight(Guid CenterId, decimal Weight);
