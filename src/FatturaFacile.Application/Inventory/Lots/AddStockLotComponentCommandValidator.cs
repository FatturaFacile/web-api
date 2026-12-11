// <copyright file="AddStockLotComponentCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// Validates <see cref="AddStockLotComponentCommand"/> (the legacy "AddLotComponentRequest").
/// </summary>
public sealed class AddStockLotComponentCommandValidator : AbstractValidator<AddStockLotComponentCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AddStockLotComponentCommandValidator"/> class.
    /// </summary>
    /// <param name="lots">The stock lots.</param>
    public AddStockLotComponentCommandValidator(IRepository<StockLot> lots)
    {
        this.Required(c => c.ComponentLotId.Value, "component_lot_id");
        this.Exists(c => c.ComponentLotId.Value, "component_lot_id", lots);
        this.Between(c => c.QuantityConsumed.Value, "quantity_consumed", 0m, max: null, exclusiveMin: true);
        this.MaxLength(c => c.Notes.Value, "notes", StockLotLink.NotesMaxLength);
    }
}
