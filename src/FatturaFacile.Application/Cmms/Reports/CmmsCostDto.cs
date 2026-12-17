// <copyright file="CmmsCostDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Maintenance costs.</summary>
/// <param name="Labor">The labour.</param>
/// <param name="Parts">The spare parts.</param>
/// <param name="Total">The total.</param>
public sealed record CmmsCostDto(decimal Labor, decimal Parts, decimal Total);
