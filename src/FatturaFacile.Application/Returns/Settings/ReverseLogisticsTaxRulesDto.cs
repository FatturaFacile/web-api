// <copyright file="ReverseLogisticsTaxRulesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// The tax rules that apply to the credit notes of returns.
/// </summary>
/// <param name="ItArt26Summary">The Italian rule on the VAT adjustment (Art. 26 DPR 633/72).</param>
/// <param name="ItArt26N22Explanation">The Italian rule on a commercial return after one year.</param>
/// <param name="ChArt41Summary">The Swiss rule on the reduction of the consideration (Art. 41 MWSTG).</param>
public sealed record ReverseLogisticsTaxRulesDto(
    [property: JsonPropertyName("it_art26_summary")] string ItArt26Summary,
    [property: JsonPropertyName("it_art26_n2_2_explanation")] string ItArt26N22Explanation,
    [property: JsonPropertyName("ch_art41_summary")] string ChArt41Summary);
