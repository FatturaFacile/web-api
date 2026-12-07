// <copyright file="BezugsteuerPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.SwissVat.Bezugsteuer;
using FluentValidation;

namespace FatturaFacile.Api.SwissVat;

/// <summary>
/// Reads the body of "POST /api/v1/swiss-vat/bezugsteuer" (Laravel "StoreBezugsteuerRequest"): a value of the wrong JSON type is a
/// 422 on its field.
/// </summary>
public sealed class BezugsteuerPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateBezugsteuerEntryCommand _command;

    private BezugsteuerPayload(JsonFieldReader reader, CreateBezugsteuerEntryCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Parses the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static BezugsteuerPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateBezugsteuerEntryCommand
        {
            SupplierId = reader.ReadGuid(body, "supplier_id").Value,
            SupplierName = reader.ReadString(body, "supplier_name").Value,
            SupplierCountry = reader.ReadString(body, "supplier_country").Value,
            SupplierVatNumber = reader.ReadString(body, "supplier_vat_number").Value,
            InvoiceNumber = reader.ReadString(body, "invoice_number").Value,
            InvoiceDate = reader.ReadDateOnly(body, "invoice_date").Value,
            ServiceCategory = reader.ReadString(body, "service_category").Value,
            Description = reader.ReadString(body, "description").Value,
            Currency = reader.ReadString(body, "currency").Value,
            OriginalNetAmount = reader.ReadDecimal(body, "original_net_amount").Value,
            ExchangeRate = reader.ReadDecimal(body, "exchange_rate").Value,
            VatRatePercent = reader.ReadDecimal(body, "vat_rate_percent").Value,
        };
        return new BezugsteuerPayload(reader, command);
    }

    /// <summary>
    /// Builds the command, failing with every field error at once when a value has the wrong JSON type.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateBezugsteuerEntryCommand> ToCommandAsync(IValidator<CreateBezugsteuerEntryCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
