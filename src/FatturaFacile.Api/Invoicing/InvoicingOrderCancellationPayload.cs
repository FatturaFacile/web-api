// <copyright file="InvoicingOrderCancellationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Orders;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of the cancellation request body of the invoicing orders: the "reason" is optional and defaults to
/// <see cref="DefaultReason"/> (Laravel "SalesOrderController::cancel").
/// </summary>
public sealed class InvoicingOrderCancellationPayload
{
    /// <summary>
    /// The reason kept when the caller gives none.
    /// </summary>
    public const string DefaultReason = "Cancelled by user";

    private readonly JsonFieldReader _reader;
    private readonly string? _reason;

    private InvoicingOrderCancellationPayload(JsonFieldReader reader, string? reason)
    {
        _reader = reader;
        _reason = reason;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static InvoicingOrderCancellationPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        return new InvoicingOrderCancellationPayload(reader, reader.ReadString(body, "reason").Value);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The order to cancel.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CancelSalesOrderCommand> EnsureTypesAsync(Guid id, IValidator<CancelSalesOrderCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CancelSalesOrderCommand(id, string.IsNullOrWhiteSpace(_reason) ? DefaultReason : _reason), validator, cancellationToken);
}
