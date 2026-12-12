// <copyright file="DockPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Dashboard;

/// <summary>
/// The period the dock utilization is measured over: from the start of the first day to the current instant.
/// </summary>
/// <param name="From">The start of the first day.</param>
/// <param name="To">The current instant.</param>
/// <param name="Days">The days of the period.</param>
public sealed record DockPeriod(DateTime From, DateTime To, int Days);
