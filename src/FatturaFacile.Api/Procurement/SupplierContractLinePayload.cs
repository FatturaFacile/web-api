// <copyright file="SupplierContractLinePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of a request to add an item to a framework agreement: supplier_catalog_id, description, uom, unit_price, tax_rate,
/// committed_quantity, price_valid_from and price_valid_to.
/// </summary>
public sealed class SupplierContractLinePayload
{
    private readonly JsonFieldReader _reader;
    private readonly SupplierContractLineInput _input;

    private SupplierContractLinePayload(JsonFieldReader reader, SupplierContractLineInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static SupplierContractLinePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new SupplierContractLineInput
        {
            SupplierCatalogId = reader.ReadGuid(body, "supplier_catalog_id"),
            Description = reader.ReadString(body, "description"),
            Uom = reader.ReadString(body, "uom"),
            UnitPrice = reader.ReadDecimal(body, "unit_price"),
            TaxRate = reader.ReadDecimal(body, "tax_rate"),
            CommittedQuantity = reader.ReadDecimal(body, "committed_quantity"),
            PriceValidFrom = reader.ReadDateOnly(body, "price_valid_from"),
            PriceValidTo = reader.ReadDateOnly(body, "price_valid_to"),
        };
        return new SupplierContractLinePayload(reader, input);
    }

    /// <summary>
    /// Builds the command once the types and the rules are checked.
    /// </summary>
    /// <param name="contractId">The agreement of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<AddSupplierContractLineCommand> EnsureAsync(Guid contractId, IValidator<AddSupplierContractLineCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new AddSupplierContractLineCommand(contractId, _input), validator, cancellationToken);
}
