// <copyright file="ProcessReverseReturnPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.ReverseReturns;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/reverse-returns" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class ProcessReverseReturnPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ProcessReverseReturnCommand _command;

    private ProcessReverseReturnPayload(JsonFieldReader reader, ProcessReverseReturnCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ProcessReverseReturnPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new ProcessReverseReturnCommand
        {
            DossierId = reader.ReadGuid(body, "dossier_id"),
            OriginalInvoiceId = reader.ReadGuid(body, "original_invoice_id"),
            RmaNumber = reader.ReadString(body, "rma_number"),
            ReturnReason = reader.ReadString(body, "return_reason"),
            IsAdvanceCrossShipping = reader.ReadBoolean(body, "is_advance_cross_shipping"),
            ReplacementShipmentRef = reader.ReadString(body, "replacement_shipment_ref"),
            BStockGrade = reader.ReadString(body, "b_stock_grade"),
            InventoryDisposition = reader.ReadString(body, "inventory_disposition"),
            OriginalInvoiceDate = reader.ReadDateOnly(body, "original_invoice_date"),
            ReturnNetAmount = reader.ReadDecimal(body, "return_net_amount"),
            VatRatePct = reader.ReadDecimal(body, "vat_rate_pct"),
            Currency = reader.ReadString(body, "currency"),
        };
        return new ProcessReverseReturnPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ProcessReverseReturnCommand> EnsureTypesAsync(IValidator<ProcessReverseReturnCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
