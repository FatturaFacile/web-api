// <copyright file="GetCorridorMonitorQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The arm's length corridor monitor.</summary>
/// <param name="FiscalYear">The fiscal year; the current one by default.</param>
/// <param name="AsOf">The date of the figures.</param>
/// <param name="BufferPct">The width of the warning zone.</param>
public sealed record GetCorridorMonitorQuery(int? FiscalYear, DateOnly? AsOf, decimal? BufferPct) : IQuery<CorridorMonitorDto>;
