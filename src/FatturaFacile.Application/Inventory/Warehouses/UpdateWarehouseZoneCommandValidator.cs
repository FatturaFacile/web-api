// <copyright file="UpdateWarehouseZoneCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Validates <see cref="UpdateWarehouseZoneCommand"/> (the legacy "UpdateWarehouseZoneRequest": both fields are optional but
/// cannot be null when sent).
/// </summary>
public sealed class UpdateWarehouseZoneCommandValidator : AbstractValidator<UpdateWarehouseZoneCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateWarehouseZoneCommandValidator"/> class.
    /// </summary>
    public UpdateWarehouseZoneCommandValidator()
    {
        this.NotNullWhenSent(c => c.Name, "name", "a string");
        this.NotNullWhenSent(c => c.ZoneType, "zone_type", "a string");
        this.MaxLength(c => c.Name.Value, "name", WarehouseZone.NameMaxLength);
        this.OneOf(c => c.ZoneType.Value, "zone_type", WarehouseLocationRules.UpdateZoneTypes);
    }
}
