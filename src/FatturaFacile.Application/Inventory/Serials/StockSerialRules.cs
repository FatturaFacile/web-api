// <copyright file="StockSerialRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// The validation rules of the fields of a serial number, shared by the creation and the change.
/// </summary>
public static class StockSerialRules
{
    /// <summary>
    /// The maximum length of the serial number text.
    /// </summary>
    public const int SerialNumberMaxLength = 120;

    /// <summary>
    /// The maximum length of the notes and of the warranty terms.
    /// </summary>
    public const int TextMaxLength = 2000;

    /// <summary>
    /// The longest warranty period, in months.
    /// </summary>
    public const int MaxWarrantyMonths = 240;

    /// <summary>
    /// Adds the rules that both the creation and the change apply.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator to add the rules to.</param>
    /// <param name="lots">The lots.</param>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="bins">The bins.</param>
    /// <param name="contacts">The contacts.</param>
    public static void AddFieldRules<T>(this AbstractValidator<T> validator, IRepository<StockLot> lots, IRepository<Warehouse> warehouses, IRepository<WarehouseBin> bins, IRepository<Contact> contacts)
        where T : IStockSerialFields
    {
        ArgumentNullException.ThrowIfNull(validator);
        validator.Exists(c => c.LotId.Value, "lot_id", lots);
        validator.OneOf(c => c.Status.Value, "status", StockSerialNumber.Statuses);
        validator.OneOf(c => c.ComplianceStatus.Value, "compliance_status", StockSerialNumber.ComplianceStatuses);
        validator.Exists(c => c.CurrentWarehouseId.Value, "current_warehouse_id", warehouses);
        validator.Exists(c => c.CurrentWarehouseBinId.Value, "current_warehouse_bin_id", bins);
        validator.BetweenInt(c => c.WarrantyMonths.Value, "warranty_months", 0, MaxWarrantyMonths);
        validator.MaxLength(c => c.WarrantyTerms.Value, "warranty_terms", TextMaxLength);
        validator.Exists(c => c.CustomerId.Value, "customer_id", contacts);
        validator.MaxLength(c => c.Notes.Value, "notes", TextMaxLength);
    }
}
