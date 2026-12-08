// <copyright file="SwissVatReconciliationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// The contribution of one source to a calculation; the figures that do not concern the source are left out.
/// </summary>
/// <param name="Source">The source: sales, purchases, bezugsteuer or adjustments.</param>
/// <param name="Count">The number of movements.</param>
public sealed record SwissVatReconciliationLineDto(string Source, int Count)
{
    /// <summary>
    /// Gets the turnover of the sales.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? TotalTurnover { get; init; }

    /// <summary>
    /// Gets the VAT invoiced on the sales.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? InvoicedVat { get; init; }

    /// <summary>
    /// Gets the deductible input VAT of the purchases.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? DeductibleInputVat { get; init; }

    /// <summary>
    /// Gets the base of the reverse charge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Base { get; init; }

    /// <summary>
    /// Gets the reverse-charge tax.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Tax { get; init; }

    /// <summary>
    /// Gets the adjustments of box 410.
    /// </summary>
    [JsonPropertyName("box_410")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Box410 { get; init; }

    /// <summary>
    /// Gets the adjustments of box 415.
    /// </summary>
    [JsonPropertyName("box_415")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Box415 { get; init; }

    /// <summary>
    /// Gets the adjustments of box 420.
    /// </summary>
    [JsonPropertyName("box_420")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Box420 { get; init; }
}
