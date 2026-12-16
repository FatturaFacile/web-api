// <copyright file="GetOverviewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.LiquidityPlanning.Forecast;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.LiquidityPlanning.Overview;

/// <summary>Gets the rolling cash forecast with its what-if scenario and crisis indicators.</summary>
public sealed record GetOverviewQuery : OverviewFields, IQuery<OverviewDto>;
