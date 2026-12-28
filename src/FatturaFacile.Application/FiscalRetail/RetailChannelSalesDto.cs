// <copyright file="RetailChannelSalesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The takings of a channel today.</summary>
/// <param name="Channel">The channel.</param>
/// <param name="Count">The sales.</param>
/// <param name="TotalGross">The total with VAT.</param>
public sealed record RetailChannelSalesDto(string Channel, int Count, decimal TotalGross);
