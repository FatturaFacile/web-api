// <copyright file="ScanBarcodeQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Scanning;

/// <summary>
/// Validates <see cref="ScanBarcodeQuery"/> (the legacy "BarcodeScanRequest").
/// </summary>
public sealed class ScanBarcodeQueryValidator : AbstractValidator<ScanBarcodeQuery>
{
    /// <summary>
    /// The longest raw payload.
    /// </summary>
    public const int PayloadMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="ScanBarcodeQueryValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    public ScanBarcodeQueryValidator(IRepository<Warehouse> warehouses)
    {
        this.Required(q => q.RawPayload.Value, "raw_payload");
        this.MaxLength(q => q.RawPayload.Value, "raw_payload", PayloadMaxLength);
        this.Required(q => q.Symbology.Value, "symbology");
        this.OneOf(q => q.Symbology.Value, "symbology", ScanBarcodeQuery.Symbologies.ToArray());
        this.Exists(q => q.WarehouseId.Value, "warehouse_id", warehouses);
    }
}
