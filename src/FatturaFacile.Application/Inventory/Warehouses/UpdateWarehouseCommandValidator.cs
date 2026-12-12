// <copyright file="UpdateWarehouseCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Validates <see cref="UpdateWarehouseCommand"/> (the legacy "UpdateWarehouseRequest"; a new code must also be unused).
/// </summary>
public sealed class UpdateWarehouseCommandValidator : AbstractValidator<UpdateWarehouseCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateWarehouseCommandValidator"/> class.
    /// </summary>
    /// <param name="warehouses">The warehouses.</param>
    /// <param name="contacts">The contacts.</param>
    public UpdateWarehouseCommandValidator(IRepository<Warehouse> warehouses, IRepository<Contact> contacts)
    {
        ArgumentNullException.ThrowIfNull(warehouses);
        this.NotNullWhenSent(c => c.Code, "code", "a string");
        this.NotNullWhenSent(c => c.Name, "name", "a string");
        this.NotNullWhenSent(c => c.Type, "type", "a string");
        this.NotNullWhenSent(c => c.WarehouseType, "warehouse_type", "a string");
        this.NotNullWhenSent(c => c.LegalOwnerType, "legal_owner_type", "a string");
        this.NotNullWhenSent(c => c.IsActive, "is_active", "true or false");
        this.AddFieldRules(contacts);
        _ = RuleFor(c => c)
            .MustAsync(async (command, ct) => command.Code.Value is not { } code || !await warehouses.AnyAsync(w => w.Code == code.Trim() && w.Id != command.Id, ct).ConfigureAwait(false))
            .WithMessage(InventoryWarehouseErrors.CodeTakenMessage)
            .OverridePropertyName("code");
    }
}
