// <copyright file="CmmsMonthCostDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>The maintenance costs of a month.</summary>
/// <param name="Month">The month, as year-month.</param>
/// <param name="Labor">The labour.</param>
/// <param name="Parts">The spare parts.</param>
/// <param name="Total">The total.</param>
public sealed record CmmsMonthCostDto(string Month, decimal Labor, decimal Parts, decimal Total);
