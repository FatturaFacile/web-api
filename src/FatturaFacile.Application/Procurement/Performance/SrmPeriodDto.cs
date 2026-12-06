// <copyright file="SrmPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Performance;

/// <summary>
/// The period of a supplier rating.
/// </summary>
/// <param name="From">The first day, as "yyyy-MM-dd".</param>
/// <param name="To">The last day, as "yyyy-MM-dd".</param>
public sealed record SrmPeriodDto(string From, string To);
