// <copyright file="StoreFrameworkOrderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.Orders;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/orders" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class StoreFrameworkOrderPayload
{
    private readonly JsonFieldReader _reader;
    private readonly StoreFrameworkOrderCommand _command;

    private StoreFrameworkOrderPayload(JsonFieldReader reader, StoreFrameworkOrderCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static StoreFrameworkOrderPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new StoreFrameworkOrderCommand
        {
            OrderKind = reader.ReadString(body, "order_kind"),
            FrameworkOrderId = reader.ReadGuid(body, "framework_order_id"),
            DossierId = reader.ReadGuid(body, "dossier_id"),
            QuoteId = reader.ReadGuid(body, "quote_id"),
            OrderNumber = reader.ReadString(body, "order_number"),
            Currency = reader.ReadString(body, "currency"),
            CeilingAmount = reader.ReadDecimal(body, "ceiling_amount"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            AtpQty = reader.ReadDecimal(body, "atp_qty"),
            CtpQty = reader.ReadDecimal(body, "ctp_qty"),
            RequestedQty = reader.ReadDecimal(body, "requested_qty"),
            ShippedQty = reader.ReadDecimal(body, "shipped_qty"),
            TotalAmount = reader.ReadDecimal(body, "total_amount"),
            Lines = reader.ReadStructure(body, "lines"),
        };
        return new StoreFrameworkOrderPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<StoreFrameworkOrderCommand> EnsureTypesAsync(IValidator<StoreFrameworkOrderCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
