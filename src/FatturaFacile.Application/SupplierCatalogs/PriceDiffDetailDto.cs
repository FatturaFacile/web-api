// <copyright file="PriceDiffDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>A report with one page of its changes.</summary>
/// <param name="Report">The report.</param>
/// <param name="Items">The items.</param>
public sealed record PriceDiffDetailDto(PriceDiffReportDto Report, GridPagedResult<PriceDiffItemDto> Items);
