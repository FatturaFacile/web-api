// <copyright file="GetDwellKpisQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DockScheduling;

/// <summary>The request to get dwell kpis.</summary>
/// <param name="DateFrom">The date from.</param>
/// <param name="DateTo">The date to.</param>
/// <param name="Carrier">The carrier.</param>
/// <param name="Liability">The liability.</param>
public sealed record GetDwellKpisQuery(string? DateFrom, string? DateTo, string? Carrier, string? Liability) : IQuery<DockDwellKpisDto>;
