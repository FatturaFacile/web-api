// <copyright file="SalesOrderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Orders;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// The fields of a sales order request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class SalesOrderPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveSalesOrderCommand _template;

    private SalesOrderPayload(JsonFieldReader reader, SaveSalesOrderCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SalesOrderPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SaveSalesOrderCommand
        {
            ContactId = reader.ReadGuid(body, "contact_id"),
            Date = reader.ReadDateOnly(body, "date"),
            Currency = reader.ReadString(body, "currency"),
            Notes = reader.ReadString(body, "notes"),
            Items = SalesOrderLinePayload.ReadItems(reader, body),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            Incoterm = reader.ReadString(body, "incoterm"),
            IncotermPlace = reader.ReadString(body, "incoterm_place"),
            Status = reader.ReadString(body, "status"),
        };
        return new SalesOrderPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveSalesOrderCommand> EnsureTypesAsync(SaveSalesOrderCommand command, IValidator<SaveSalesOrderCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the save command.
    /// </summary>
    /// <param name="id">The order to update, or <see langword="null"/> to create one.</param>
    /// <returns>The command.</returns>
    public SaveSalesOrderCommand ToCommand(Guid? id) => _template with { Id = id };
}
