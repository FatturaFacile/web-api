// <copyright file="SupplierPricePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.Catalogs;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of a request to add a price to a catalogue entry: currency, min_quantity, unit_price, valid_from and valid_to.
/// </summary>
public sealed class SupplierPricePayload
{
    private readonly JsonFieldReader _reader;
    private readonly SupplierPriceInput _input;

    private SupplierPricePayload(JsonFieldReader reader, SupplierPriceInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static SupplierPricePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new SupplierPriceInput
        {
            Currency = reader.ReadString(body, "currency"),
            MinQuantity = reader.ReadDecimal(body, "min_quantity"),
            UnitPrice = reader.ReadDecimal(body, "unit_price"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
        };
        return new SupplierPricePayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="catalogId">The entry of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<AddSupplierPriceCommand> EnsureAsync(Guid catalogId, IValidator<AddSupplierPriceCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new AddSupplierPriceCommand(catalogId, _input), validator, cancellationToken);
}
