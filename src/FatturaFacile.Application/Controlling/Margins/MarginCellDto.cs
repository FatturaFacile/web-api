// <copyright file="MarginCellDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Margins;

/// <summary>A cell of the cross-tab.</summary>
/// <param name="Row">The row key.</param>
/// <param name="Col">The column key.</param>
/// <param name="Value">The measure asked.</param>
/// <param name="Metrics">All the figures.</param>
public sealed record MarginCellDto(string Row, string Col, decimal Value, MarginMetricsDto Metrics);
