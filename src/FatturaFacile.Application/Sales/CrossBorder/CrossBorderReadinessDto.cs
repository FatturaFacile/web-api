// <copyright file="CrossBorderReadinessDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.CrossBorder;

/// <summary>
/// Whether a document carries what customs and Intrastat need.
/// </summary>
/// <param name="CrossBorder">Whether the supply crosses a border.</param>
/// <param name="Regime">The VAT regime, <see langword="null"/> for a domestic supply.</param>
/// <param name="Ready">Whether nothing is missing.</param>
/// <param name="Issues">What is missing.</param>
public sealed record CrossBorderReadinessDto(bool CrossBorder, CrossBorderVatRegimeDto? Regime, bool Ready, IReadOnlyList<CrossBorderIssueDto> Issues);
