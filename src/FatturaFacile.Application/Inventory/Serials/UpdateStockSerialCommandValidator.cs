// <copyright file="UpdateStockSerialCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Serials;

/// <summary>
/// Validates <see cref="UpdateStockSerialCommand"/> (the legacy "UpdateStockSerialRequest"): the statuses are "sometimes" fields, so
/// they may be left out but not emptied.
/// </summary>
public sealed class UpdateStockSerialCommandValidator : AbstractValidator<UpdateStockSerialCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateStockSerialCommandValidator"/> class.
    /// </summary>
    /// <param name="lots">The lots.</param>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="bins">The bins.</param>
    /// <param name="contacts">The contacts.</param>
    public UpdateStockSerialCommandValidator(IRepository<StockLot> lots, IRepository<Warehouse> warehouses, IRepository<WarehouseBin> bins, IRepository<Contact> contacts)
    {
        this.NotNullWhenSent(c => c.Status, "status", "a string");
        this.NotNullWhenSent(c => c.ComplianceStatus, "compliance_status", "a string");
        this.AddFieldRules(lots, warehouses, bins, contacts);
    }
}
