// <copyright file="RecordLex398EntryPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The body of a register entry.</summary>
/// <param name="EntryDate">The date.</param>
/// <param name="DocumentNumber">The document number.</param>
/// <param name="Counterparty">The counterparty.</param>
/// <param name="Description">The description.</param>
/// <param name="TaxableAmount">The taxable amount.</param>
/// <param name="VatRate">The VAT rate.</param>
/// <param name="VatAmount">The VAT amount.</param>
public sealed record RecordLex398EntryPayload(
    [property: JsonPropertyName("entry_date")] DateOnly? EntryDate,
    [property: JsonPropertyName("document_number")] string? DocumentNumber,
    [property: JsonPropertyName("counterparty")] string? Counterparty,
    [property: JsonPropertyName("description")] string? Description,
    [property: JsonPropertyName("taxable_amount"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? TaxableAmount,
    [property: JsonPropertyName("vat_rate"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? VatRate,
    [property: JsonPropertyName("vat_amount"), JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)] decimal? VatAmount);
