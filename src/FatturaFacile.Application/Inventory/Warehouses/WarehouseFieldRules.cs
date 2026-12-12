// <copyright file="WarehouseFieldRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// The rules the creation and the change of a warehouse share.
/// </summary>
public static class WarehouseFieldRules
{
    /// <summary>
    /// The values of the "type" field.
    /// </summary>
    public static readonly IReadOnlyList<string> Types = ["standard", "van", "transit", "quarantine", "consignment", "virtual"];

    /// <summary>
    /// The values of the "warehouse_type" field.
    /// </summary>
    public static readonly IReadOnlyList<string> WarehouseTypes = ["standard", "transit", "mobile_van", "customer_consignment", "vendor_consignment", "subcontractor"];

    /// <summary>
    /// The values of the "legal_owner_type" field.
    /// </summary>
    public static readonly IReadOnlyList<string> LegalOwnerTypes = ["company", "vendor", "customer"];

    /// <summary>
    /// Adds the rules of the fields both commands accept.
    /// </summary>
    /// <typeparam name="T">The command type.</typeparam>
    /// <param name="validator">The validator.</param>
    /// <param name="contacts">The contacts.</param>
    public static void AddFieldRules<T>(this AbstractValidator<T> validator, IRepository<Contact> contacts)
        where T : IWarehouseFields
    {
        ArgumentNullException.ThrowIfNull(validator);
        validator.MaxLength(c => c.Code.Value, "code", Warehouse.CodeMaxLength);
        validator.MaxLength(c => c.Name.Value, "name", Warehouse.NameMaxLength);
        validator.OneOf(c => c.Type.Value, "type", Types);
        validator.OneOf(c => c.WarehouseType.Value, "warehouse_type", WarehouseTypes);
        validator.OneOf(c => c.PickingStrategy.Value, "picking_strategy", StockItem.PickingStrategies);
        validator.OneOf(c => c.LegalOwnerType.Value, "legal_owner_type", LegalOwnerTypes);
        validator.Exists(c => c.OwnerContactId.Value, "owner_contact_id", contacts);
        validator.MaxLength(c => c.Address.Value, "address", 255);
        validator.MaxLength(c => c.City.Value, "city", 100);
        validator.MaxLength(c => c.PostalCode.Value, "postal_code", 20);
        validator.MaxLength(c => c.Country.Value, "country", 2);
    }
}
