// <copyright file="SalesOrderCancellationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Orders;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of a sales order cancellation request body.
/// </summary>
public sealed class SalesOrderCancellationPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CancelSalesOrderCommand _template;

    private SalesOrderCancellationPayload(JsonFieldReader reader, CancelSalesOrderCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SalesOrderCancellationPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new CancelSalesOrderCommand(Guid.Empty, reader.ReadString(body, "reason").Value);
        return new SalesOrderCancellationPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CancelSalesOrderCommand> EnsureTypesAsync(CancelSalesOrderCommand command, IValidator<CancelSalesOrderCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the cancel command.
    /// </summary>
    /// <param name="id">The order to cancel.</param>
    /// <returns>The command.</returns>
    public CancelSalesOrderCommand ToCommand(Guid id) => _template with { Id = id };
}
