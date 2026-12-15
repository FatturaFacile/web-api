// <copyright file="WmsEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;

namespace FatturaFacile.UnitTests.Domain.Wms;

public sealed class WmsEntitiesTests
{
    private static readonly Guid Warehouse = Guid.CreateVersion7();

    [Fact]
    public void TheDockDirections_ListEveryAcceptedValue() =>
        Assert.Equal(["inbound", "outbound", "both"], WmsDockDirections.All);

    [Fact]
    public void TheDockDoor_IsCreatedAndChanged()
    {
        var door = new DockDoor(Warehouse, "D1", "Gate", WmsDockDirections.Inbound, isActive: true, "Notes");
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        door.AssignTenant(tenant);
        door.AssignCompany(company);

        door.Change("D2", name: null, WmsDockDirections.Both, isActive: false, notes: null);

        Assert.Equal((Warehouse, "D2", null, "both", false, null, tenant, company), (door.WarehouseId, door.Code, door.Name, door.Direction, door.IsActive, door.Notes, door.TenantId, door.CompanyId));
    }

    [Fact]
    public void TheDockDoor_RefusesAnUnknownDirectionAndOverlongText()
    {
        var door = new DockDoor(Warehouse, "D1", null, WmsDockDirections.Both, isActive: true, notes: null);

        Assert.Throws<ArgumentOutOfRangeException>(() => door.Change("D1", null, "sideways", isActive: true, null));
        Assert.ThrowsAny<ArgumentException>(() => door.Change(new string('c', DockDoor.CodeMaxLength + 1), null, WmsDockDirections.Both, isActive: true, null));
        Assert.ThrowsAny<ArgumentException>(() => door.Change(" ", null, WmsDockDirections.Both, isActive: true, null));
    }

    [Fact]
    public void TheCarrierService_IsCreatedAndChanged()
    {
        var service = new CarrierService(Warehouse, Terms());
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        service.AssignTenant(tenant);
        service.AssignCompany(company);

        Assert.Equal((Warehouse, "EXP", "Express", new TimeOnly(17, 30), 5000, 12.346m, 2, "CHF", true, tenant, company), (service.ShippingCarrierId, service.Code, service.Name, service.CutoffTime, service.VolumetricDivisor, service.MaxWeightKg, service.TransitDays, service.Currency, service.IsActive, service.TenantId, service.CompanyId));
        Assert.Equal([new CarrierRateBand("EU", 5m, 9m)], service.RateCard);

        service.Change(new CarrierServiceTerms { Code = "ECO", Name = "Economy", Currency = "eur", IsActive = false });

        Assert.Equal(("ECO", null, 0, null, "EUR", false, 0), (service.Code, service.CutoffTime, service.VolumetricDivisor, service.MaxWeightKg, service.Currency, service.IsActive, service.RateCard.Count));
    }

    [Fact]
    public void TheCarrierService_RefusesMissingValues()
    {
        var service = new CarrierService(Warehouse, Terms());

        Assert.Throws<ArgumentNullException>(() => service.Change(null!));
        Assert.ThrowsAny<ArgumentException>(() => service.Change(new CarrierServiceTerms { Code = string.Empty, Name = "X", Currency = "EUR" }));
        Assert.ThrowsAny<ArgumentException>(() => service.Change(new CarrierServiceTerms { Code = "X", Name = "X", Currency = "EURO" }));
    }

    [Fact]
    public void TheCartonType_IsCreatedRoundedAndChanged()
    {
        var carton = new CartonType("BOX", "Box", (40.555m, 30m, 20.004m), (0.4m, 15.0004m), 0.12346m, isActive: true);
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        carton.AssignTenant(tenant);
        carton.AssignCompany(company);

        Assert.Equal(("BOX", 40.56m, 30m, 20m, 0.4m, 15m, 0.1235m, true, tenant, company), (carton.Code, carton.LengthCm, carton.WidthCm, carton.HeightCm, carton.TareWeightKg, carton.MaxWeightKg, carton.UnitCost, carton.IsActive, carton.TenantId, carton.CompanyId));

        carton.Change("BIG", "Big", (1m, 2m, 3m), (0m, null), unitCost: null, isActive: false);

        Assert.Equal(("BIG", 1m, 3m, null, null, false), (carton.Code, carton.LengthCm, carton.HeightCm, carton.MaxWeightKg, carton.UnitCost, carton.IsActive));
        Assert.ThrowsAny<ArgumentException>(() => carton.Change(string.Empty, "Big", (1m, 1m, 1m), (0m, null), null, isActive: true));
    }

    private static CarrierServiceTerms Terms() =>
        new()
        {
            Code = "EXP",
            Name = "Express",
            CutoffTime = new TimeOnly(17, 30),
            VolumetricDivisor = 5000,
            MaxWeightKg = 12.3456m,
            TransitDays = 2,
            TrackingUrlTemplate = "https://t.example/{id}",
            Currency = "chf",
            RateCard = [new CarrierRateBand("EU", 5m, 9m)],
        };
}
