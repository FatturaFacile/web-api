// <copyright file="WarehouseRuleExtensionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.UnitTests.TestDoubles;
using FluentValidation;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class WarehouseRuleExtensionsTests
{
    private readonly Warehouse _warehouse = new("W", "Warehouse");

    [Fact]
    public void MustBeTenantWarehouse_RequiresItsArguments()
    {
        var validator = new InlineValidator<Holder>();

        Assert.Throws<ArgumentNullException>(() => WarehouseRuleExtensions.MustBeTenantWarehouse<Holder>(null!, new InMemoryRepository<Warehouse>()));
        Assert.Throws<ArgumentNullException>(() => validator.RuleFor(h => h.Warehouse).MustBeTenantWarehouse(null!));
    }

    [Fact]
    public async Task MustBeTenantWarehouse_AcceptsNoValueAndKnownWarehousesOnly()
    {
        var validator = new InlineValidator<Holder>();
        _ = validator.RuleFor(h => h.Warehouse).MustBeTenantWarehouse(new InMemoryRepository<Warehouse>(_warehouse));

        var none = await validator.ValidateAsync(new Holder(null));
        var known = await validator.ValidateAsync(new Holder(_warehouse.Id));
        var unknown = await validator.ValidateAsync(new Holder(Guid.NewGuid()));

        Assert.True(none.IsValid);
        Assert.True(known.IsValid);
        var error = Assert.Single(unknown.Errors);
        Assert.Equal((WarehouseRuleExtensions.Field, WarehouseRuleExtensions.InvalidMessage), (error.PropertyName, error.ErrorMessage));
    }

    private sealed record Holder(Guid? Warehouse);
}
