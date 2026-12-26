// <copyright file="MonthlySalesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Forecasting;

/// <summary>The sales of a month.</summary>
/// <param name="Month">The month (yyyy-MM).</param>
/// <param name="Quantity">The quantity.</param>
public sealed record MonthlySalesDto(string Month, decimal Quantity);
