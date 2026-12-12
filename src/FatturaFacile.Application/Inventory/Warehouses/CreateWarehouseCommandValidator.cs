// <copyright file="CreateWarehouseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Validates <see cref="CreateWarehouseCommand"/> (the legacy "StoreWarehouseRequest"; the code must also be unused).
/// </summary>
public sealed class CreateWarehouseCommandValidator : AbstractValidator<CreateWarehouseCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateWarehouseCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="contacts">The contacts.</param>
    public CreateWarehouseCommandValidator(IRepository<Warehouse> warehouses, IRepository<Contact> contacts)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        this.Required(c => c.Code.Value, "code");
        this.Required(c => c.Name.Value, "name");
        this.Required(c => c.Type.Value, "type");
        this.AddFieldRules(contacts);
        _ = RuleFor(c => c.Code.Value)
            .MustAsync(async (code, ct) => code is null || !await warehouses.AnyAsync(w => w.Code == code.Trim(), ct).ConfigureAwait(false))
            .WithMessage(InventoryWarehouseErrors.CodeTakenMessage)
            .OverridePropertyName("code");
    }
}
