// <copyright file="GetConfidenceBandsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Forecasting;

/// <summary>Reads the chart series of the latest run, or of a named one.</summary>
/// <param name="RunId">The run, or any.</param>
/// <param name="HorizonDays">91 or 365, or any.</param>
public sealed record GetConfidenceBandsQuery(Guid? RunId, int? HorizonDays) : IQuery<ConfidenceBandsDto>;
