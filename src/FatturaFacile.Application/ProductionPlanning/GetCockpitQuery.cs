// <copyright file="GetCockpitQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Reads the cockpit.</summary>
/// <param name="WindowDays">The days of the KPI window, clamped to 1-365.</param>
public sealed record GetCockpitQuery(int WindowDays) : IQuery<CockpitDto>;
