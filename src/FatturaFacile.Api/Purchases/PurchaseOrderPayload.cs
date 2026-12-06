// <copyright file="PurchaseOrderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Purchases.Orders;
using FluentValidation;

namespace FatturaFacile.Api.Purchases;

/// <summary>
/// The fields of a purchase order request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class PurchaseOrderPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SavePurchaseOrderCommand _template;

    private PurchaseOrderPayload(JsonFieldReader reader, SavePurchaseOrderCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static PurchaseOrderPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SavePurchaseOrderCommand
        {
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            Date = reader.ReadDateOnly(body, "date"),
            DeliveryDueDate = reader.ReadDateOnly(body, "delivery_due_date"),
            Currency = reader.ReadString(body, "currency"),
            Notes = reader.ReadString(body, "notes"),
            Items = PurchaseOrderLinePayload.ReadItems(reader, body),
        };
        return new PurchaseOrderPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SavePurchaseOrderCommand> EnsureTypesAsync(SavePurchaseOrderCommand command, IValidator<SavePurchaseOrderCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the command.
    /// </summary>
    /// <param name="id">The order to update, or <see langword="null"/> to create one.</param>
    /// <returns>The command.</returns>
    public SavePurchaseOrderCommand ToCommand(Guid? id) => _template with { Id = id };
}
