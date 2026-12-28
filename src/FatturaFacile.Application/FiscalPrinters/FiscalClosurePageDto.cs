// <copyright file="FiscalClosurePageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>A page of closures with the figures of the selection.</summary>
/// <param name="Page">The page.</param>
/// <param name="Kpis">The figures.</param>
public sealed record FiscalClosurePageDto(GridPagedResult<FiscalClosureDto> Page, FiscalClosureKpisDto Kpis);
