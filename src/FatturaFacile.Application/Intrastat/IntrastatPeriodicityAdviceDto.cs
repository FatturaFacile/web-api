// <copyright file="IntrastatPeriodicityAdviceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Intrastat;

/// <summary>What the invoices of the four quarters before a quarter say about the periodicity of the lists.</summary>
/// <param name="Year">The year of the quarter.</param>
/// <param name="Quarter">The quarter.</param>
/// <param name="QuartersMeasured">The four quarters before, oldest first, as "2025-Q1".</param>
/// <param name="SalesGoods">Sales of goods, INTRA-1 bis.</param>
/// <param name="SalesServices">Services rendered, INTRA-1 quater.</param>
/// <param name="PurchasesGoods">Purchases of goods, INTRA-2 bis.</param>
/// <param name="PurchasesServices">Services received, INTRA-2 quater.</param>
/// <param name="AnnualFlowsAbove20Million">The flows of goods of the year before.</param>
/// <param name="UnclassifiedTotals">The amounts that could not be told apart between goods and services, by flow.</param>
/// <param name="Notes">The rules to keep in mind.</param>
public sealed record IntrastatPeriodicityAdviceDto(
    int Year,
    int Quarter,
    IReadOnlyList<string> QuartersMeasured,
    IntrastatSalesAdviceDto SalesGoods,
    IntrastatSalesAdviceDto SalesServices,
    IntrastatPurchasesAdviceDto PurchasesGoods,
    IntrastatPurchasesAdviceDto PurchasesServices,
    [property: JsonPropertyName("annual_flows_above_20_million")] IntrastatAnnualFlowsDto AnnualFlowsAbove20Million,
    IReadOnlyDictionary<string, long> UnclassifiedTotals,
    IReadOnlyList<string> Notes);
