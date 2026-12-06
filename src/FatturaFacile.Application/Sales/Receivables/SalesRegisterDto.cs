// <copyright file="SalesRegisterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The sales register of a period (Laravel "SalesReportService::salesRegister").
/// </summary>
/// <param name="From">The first day.</param>
/// <param name="To">The last day.</param>
/// <param name="Documents">The documents.</param>
/// <param name="Totals">The totals by currency.</param>
public sealed record SalesRegisterDto(
    DateOnly From,
    DateOnly To,
    IReadOnlyList<SalesRegisterRowDto> Documents,
    IReadOnlyList<SalesRegisterTotalDto> Totals);
