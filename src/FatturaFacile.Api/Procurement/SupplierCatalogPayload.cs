// <copyright file="SupplierCatalogPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Catalogs;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the registration and of the update of a catalogue entry: supplier_id, supplier_part_number, internal_sku, name,
/// description, uom, lead_time_days, minimum_order_quantity and is_active.
/// </summary>
public sealed class SupplierCatalogPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SupplierCatalogInput _input;

    private SupplierCatalogPayload(JsonFieldReader reader, SupplierCatalogInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static SupplierCatalogPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new SupplierCatalogInput
        {
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            SupplierPartNumber = reader.ReadString(body, "supplier_part_number"),
            InternalSku = reader.ReadString(body, "internal_sku"),
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            Uom = reader.ReadString(body, "uom"),
            LeadTimeDays = reader.ReadInt(body, "lead_time_days"),
            MinimumOrderQuantity = reader.ReadDecimal(body, "minimum_order_quantity"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return new SupplierCatalogPayload(reader, input);
    }

    /// <summary>
    /// Builds the registration command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateSupplierCatalogCommand> EnsureCreateAsync(IValidator<CreateSupplierCatalogCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CreateSupplierCatalogCommand(_input), validator, cancellationToken);

    /// <summary>
    /// Builds the update command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The entry of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateSupplierCatalogCommand> EnsureUpdateAsync(Guid id, IValidator<UpdateSupplierCatalogCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new UpdateSupplierCatalogCommand(id, _input), validator, cancellationToken);
}
