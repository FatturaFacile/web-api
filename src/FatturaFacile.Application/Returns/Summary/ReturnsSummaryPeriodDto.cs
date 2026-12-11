// <copyright file="ReturnsSummaryPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Summary;

/// <summary>
/// The period of the returns dashboard.
/// </summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
public sealed record ReturnsSummaryPeriodDto(DateOnly From, DateOnly To);
