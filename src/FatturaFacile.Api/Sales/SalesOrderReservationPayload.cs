// <copyright file="SalesOrderReservationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Orders;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The optional body of a stock reservation request.
/// </summary>
public sealed class SalesOrderReservationPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ReserveSalesOrderCommand _template;

    private SalesOrderReservationPayload(JsonFieldReader reader, ReserveSalesOrderCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body (may be empty).</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SalesOrderReservationPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new ReserveSalesOrderCommand(Guid.Empty) { WarehouseId = reader.ReadGuid(body, "warehouse_id") };
        return new SalesOrderReservationPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ReserveSalesOrderCommand> EnsureTypesAsync(ReserveSalesOrderCommand command, IValidator<ReserveSalesOrderCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the reserve command.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <returns>The command.</returns>
    public ReserveSalesOrderCommand ToCommand(Guid id) => _template with { Id = id };
}
