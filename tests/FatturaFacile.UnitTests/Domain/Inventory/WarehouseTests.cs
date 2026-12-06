// <copyright file="WarehouseTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class WarehouseTests
{
    [Fact]
    public void Constructor_TrimsTheTextAndAppliesTheDefaults()
    {
        var warehouse = new Warehouse(" MAIN ", " Main depot ", isPrimary: true);

        Assert.Equal(("MAIN", "Main depot", true, true), (warehouse.Code, warehouse.Name, warehouse.IsPrimary, warehouse.IsActive));
        Assert.Equal((Warehouse.StandardType, Warehouse.CompanyOwner, false), (warehouse.WarehouseType, warehouse.LegalOwnerType, warehouse.IsVirtual));
        Assert.Null(warehouse.TenantId);
        Assert.Null(warehouse.CompanyId);
        Assert.Null(warehouse.Address);
    }

    [Theory]
    [InlineData(null, "name")]
    [InlineData(" ", "name")]
    [InlineData("code", null)]
    [InlineData("code", " ")]
    public void Constructor_RequiresACodeAndAName(string? code, string? name) =>
        Assert.ThrowsAny<ArgumentException>(() => new Warehouse(code!, name!));

    [Fact]
    public void Assign_SetsTheTenantAndTheCompany()
    {
        var (tenant, company) = (Guid.NewGuid(), Guid.NewGuid());
        var warehouse = new Warehouse("W", "Warehouse");

        warehouse.AssignTenant(tenant);
        warehouse.AssignCompany(company);

        Assert.Equal((tenant, company), (warehouse.TenantId, warehouse.CompanyId));
    }

    [Fact]
    public void SetLocation_StoresTheAddressData()
    {
        var warehouse = new Warehouse("W", "Warehouse");
        var address = JsonElement.Parse("{\"street\":\"Via Roma 1\"}");

        warehouse.SetLocation("Lugano", "6900", "CH", address);

        Assert.Equal(("Lugano", "6900", "CH"), (warehouse.City, warehouse.PostalCode, warehouse.Country));
        Assert.Equal("Via Roma 1", warehouse.Address!.Value.GetProperty("street").GetString());
    }

    [Fact]
    public void SetOperations_StoresTheOperationalData()
    {
        var (user, owner) = (Guid.NewGuid(), Guid.NewGuid());
        var warehouse = new Warehouse("W", "Warehouse");

        warehouse.SetOperations("transit", "consignment", "fifo", isVirtual: true, user, owner);

        Assert.Equal(("transit", "consignment", "fifo", true), (warehouse.WarehouseType, warehouse.LegalOwnerType, warehouse.PickingStrategy, warehouse.IsVirtual));
        Assert.Equal((user, owner), (warehouse.AssignedUserId, warehouse.OwnerContactId));
    }

    [Theory]
    [InlineData(null, "owner")]
    [InlineData(" ", "owner")]
    [InlineData("type", null)]
    [InlineData("type", " ")]
    public void SetOperations_RequiresTheTypes(string? type, string? owner)
    {
        var warehouse = new Warehouse("W", "Warehouse");

        Assert.ThrowsAny<ArgumentException>(() => warehouse.SetOperations(type!, owner!, null, isVirtual: false, null, null));
    }

    [Fact]
    public void SetActive_TogglesTheFlag()
    {
        var warehouse = new Warehouse("W", "Warehouse");

        warehouse.SetActive(false);

        Assert.False(warehouse.IsActive);
    }
}
