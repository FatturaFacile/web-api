// <copyright file="StockLotRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// The validation rules of the fields of a stock lot (the legacy "StoreStockLotRequest"), shared by the creation and the change.
/// </summary>
public static class StockLotRules
{
    /// <summary>
    /// The maximum length of the block reason.
    /// </summary>
    public const int BlockReasonMaxLength = 1000;

    /// <summary>
    /// The maximum length of the notes of a lot.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <summary>
    /// Adds the rules that both the creation and the change apply.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator to add the rules to.</param>
    /// <param name="items">The stock items.</param>
    /// <param name="products">The catalogue products.</param>
    /// <param name="contacts">The contacts.</param>
    public static void AddFieldRules<T>(this AbstractValidator<T> validator, IRepository<StockItem> items, IRepository<CatalogProduct> products, IRepository<Contact> contacts)
        where T : IStockLotFields
    {
        ArgumentNullException.ThrowIfNull(validator);
        validator.Exists(c => c.StockItemId.Value, "stock_item_id", items);
        validator.Exists(c => c.ProductId.Value, "product_id", products);
        validator.Exists(c => c.SupplierId.Value, "supplier_id", contacts);
        validator.MaxLength(c => c.LotNumber.Value, "lot_number", StockLot.LotNumberMaxLength);
        validator.OneOf(c => c.LotLevel.Value, "lot_level", StockLot.Levels);
        validator.MaxLength(c => c.SupplierLotNumber.Value, "supplier_lot_number", StockLot.LotNumberMaxLength);
        validator.MaxLength(c => c.SerialOrSscc.Value, "serial_or_sscc", StockLot.LotNumberMaxLength);
        validator.OneOf(c => c.ComplianceStatus.Value, "compliance_status", StockLot.ComplianceStatuses);
        validator.MaxLength(c => c.BlockReason.Value, "block_reason", BlockReasonMaxLength);
        validator.MaxLength(c => c.CertificationScheme.Value, "certification_scheme", 100);
        validator.MaxLength(c => c.CertificationReference.Value, "certification_reference", 150);
        validator.MaxLength(c => c.CoaReference.Value, "coa_reference", 150);
        validator.MaxLength(c => c.Notes.Value, "notes", NotesMaxLength);
    }
}
