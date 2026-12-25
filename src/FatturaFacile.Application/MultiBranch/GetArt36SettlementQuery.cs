// <copyright file="GetArt36SettlementQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Computes the periodic VAT settlement of the separate activities.</summary>
/// <param name="Year">The year.</param>
/// <param name="PeriodType">"monthly" or "quarterly".</param>
/// <param name="Period">The month or quarter.</param>
/// <param name="OpeningCredit">The credit of the previous year.</param>
public sealed record GetArt36SettlementQuery(int? Year, string? PeriodType, int? Period, decimal? OpeningCredit) : IQuery<Art36SettlementDto>;
