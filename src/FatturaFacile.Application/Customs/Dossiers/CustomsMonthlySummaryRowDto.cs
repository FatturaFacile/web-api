// <copyright file="CustomsMonthlySummaryRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>One dossier of a monthly summary; costs and result are left out for callers who may not see them.</summary>
/// <param name="DossierNumber">The number.</param>
/// <param name="Status">The status.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Revenue">The revenue.</param>
/// <param name="DirectCosts">The direct costs.</param>
/// <param name="Result">The result.</param>
public sealed record CustomsMonthlySummaryRowDto(
    string DossierNumber,
    string Status,
    string Currency,
    decimal Revenue,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] decimal? DirectCosts,
    [property: JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] decimal? Result);
