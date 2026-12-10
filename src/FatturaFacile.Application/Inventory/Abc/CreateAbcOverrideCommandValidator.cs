// <copyright file="CreateAbcOverrideCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Abc;

/// <summary>
/// Validates <see cref="CreateAbcOverrideCommand"/> (the legacy "AbcOverrideRequest").
/// </summary>
public sealed class CreateAbcOverrideCommandValidator : AbstractValidator<CreateAbcOverrideCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateAbcOverrideCommandValidator"/> class.
    /// </summary>
    /// <param name="items">The stock items.</param>
    public CreateAbcOverrideCommandValidator(IRepository<StockItem> items)
    {
        this.Required(c => c.StockItemId.Value, "stock_item_id");
        this.Exists(c => c.StockItemId.Value, "stock_item_id", items);
        _ = RuleFor(c => c.AbcClass.HasValue)
            .Must(present => present)
            .WithMessage("The abc class field must be present.")
            .OverridePropertyName("abc_class");
        this.OneOf(c => c.AbcClass.Value, "abc_class", StockItem.AbcClasses.ToArray());
        this.Required(c => c.Reason.Value, "reason");
        this.MaxLength(c => c.Reason.Value, "reason", InventoryAbcOverride.ReasonMaxLength);
    }
}
