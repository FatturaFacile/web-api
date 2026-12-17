// <copyright file="CmmsCostReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Reports;

/// <summary>Maintenance costs by asset and by month.</summary>
/// <param name="ByAsset">By asset, the most expensive first.</param>
/// <param name="ByMonth">By month of creation of the order.</param>
public sealed record CmmsCostReportDto(IReadOnlyList<CmmsAssetCostDto> ByAsset, IReadOnlyList<CmmsMonthCostDto> ByMonth);
