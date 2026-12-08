// <copyright file="ItalianVatReceiptsPayloads.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ItalianVat.Receipts;
using FluentValidation;

namespace FatturaFacile.Api.ItalianVat;

/// <summary>
/// Reads the bodies of the daily receipts endpoints.
/// </summary>
public static class ItalianVatReceiptsPayloads
{
    /// <summary>Reads the body of a ventilation preview.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewItalianVatVentilationQuery> ReadPreviewAsync(JsonElement body, IValidator<PreviewItalianVatVentilationQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewItalianVatVentilationQuery
        {
            EntryDate = reader.ReadDateOnly(body, "entry_date").Value,
            GrossTakings = reader.ReadDecimal(body, "gross_takings").Value,
            PurchaseBasis = ReadBasis(reader, body),
            SectionId = reader.ReadGuid(body, "section_id").Value,
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of a ventilation to register.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RegisterItalianVatVentilationCommand> ReadVentilationAsync(JsonElement body, IValidator<RegisterItalianVatVentilationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RegisterItalianVatVentilationCommand
        {
            EntryDate = reader.ReadDateOnly(body, "entry_date").Value,
            GrossTakings = reader.ReadDecimal(body, "gross_takings").Value,
            PurchaseBasis = ReadBasis(reader, body),
            SectionId = reader.ReadGuid(body, "section_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of takings split by rate.</summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RegisterItalianVatReceiptsByRateCommand> ReadByRateAsync(JsonElement body, IValidator<RegisterItalianVatReceiptsByRateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var entryDate = reader.ReadDateOnly(body, "entry_date").Value;
        var lines = reader.ReadArray(body, "lines").Value?.Select((item, index) =>
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"lines.{index}.");
            return new ItalianVatReceiptLine(
                reader.ReadDecimal(item, "rate", prefix + "rate").Value,
                reader.ReadDecimal(item, "gross", prefix + "gross").Value,
                reader.ReadString(item, "nature", prefix + "nature").Value);
        }).ToList();
        var command = new RegisterItalianVatReceiptsByRateCommand(entryDate, lines, reader.ReadGuid(body, "section_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static List<ItalianVatPurchaseBasisLine>? ReadBasis(JsonFieldReader reader, JsonElement body) =>
        reader.ReadArray(body, "purchase_basis").Value?.Select((item, index) =>
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"purchase_basis.{index}.");
            return new ItalianVatPurchaseBasisLine(
                reader.ReadDecimal(item, "rate", prefix + "rate").Value,
                reader.ReadDecimal(item, "amount", prefix + "amount").Value,
                reader.ReadString(item, "nature", prefix + "nature").Value);
        }).ToList();
}
