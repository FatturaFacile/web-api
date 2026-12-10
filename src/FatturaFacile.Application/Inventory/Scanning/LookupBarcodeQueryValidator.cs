// <copyright file="LookupBarcodeQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Scanning;

/// <summary>
/// Validates <see cref="LookupBarcodeQuery"/> (the legacy "WmsQueryRequest" of the route "inventory.barcode.lookup").
/// </summary>
public sealed class LookupBarcodeQueryValidator : AbstractValidator<LookupBarcodeQuery>
{
    /// <summary>
    /// The longest code.
    /// </summary>
    public const int CodeMaxLength = 200;

    /// <summary>
    /// Initializes a new instance of the <see cref="LookupBarcodeQueryValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    public LookupBarcodeQueryValidator(IRepository<Warehouse> warehouses)
    {
        this.Required(q => q.Code, "code");
        this.MaxLength(q => q.Code, "code", CodeMaxLength);
        this.Exists(q => q.WarehouseId, "warehouse_id", warehouses);
    }
}
