// <copyright file="EbillDashboardStage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Transmissions;

/// <summary>
/// The transmissions in one stage.
/// </summary>
/// <param name="Count">How many.</param>
/// <param name="Amounts">Their amount per currency.</param>
public sealed record EbillDashboardStage(int Count, IReadOnlyDictionary<string, decimal> Amounts);
