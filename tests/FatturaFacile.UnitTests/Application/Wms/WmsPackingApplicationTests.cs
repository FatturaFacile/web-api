// <copyright file="WmsPackingApplicationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.ItemProfiles;
using FatturaFacile.Application.Wms.PackingStations;
using FatturaFacile.Application.Wms.PickingCarts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.UnitTests.Application.Wms;

public sealed class WmsPackingApplicationTests
{
    private static readonly Guid Warehouse = Guid.CreateVersion7();

    private static readonly DateTime Now = new(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void TheErrors_CarryTheirCodes()
    {
        Assert.Equal(WmsErrors.StockItemNotFoundCode, WmsErrors.StockItemNotFound().Code);
        Assert.Equal(WmsErrors.PickingCartNotFoundCode, WmsErrors.PickingCartNotFound().Code);
        Assert.Equal(WmsErrors.PackingStationNotFoundCode, WmsErrors.PackingStationNotFound().Code);
        Assert.IsType<BusinessRuleViolationException>(WmsErrors.CartInUse());
        Assert.Equal(WmsErrors.CartInUseCode, WmsErrors.CartInUse().Code);
        Assert.Equal(WmsErrors.CartStatusManagedCode, WmsErrors.CartStatusManaged().Code);
        Assert.Equal(WmsErrors.ScaleNotBridgeCode, WmsErrors.ScaleNotBridge().Code);
    }

    [Fact]
    public void TheItemProfile_NeedsAllDimensionsOrNone_AndRoundsThem()
    {
        var item = Guid.CreateVersion7();
        var profile = new ItemLogisticsProfile(item, (1.005m, 2m, 3m), isStackable: false);
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        profile.AssignTenant(tenant);
        profile.AssignCompany(company);

        Assert.Equal((item, 1.01m, 2m, 3m, false, tenant, company), (profile.StockItemId, profile.LengthCm, profile.WidthCm, profile.HeightCm, profile.IsStackable, profile.TenantId, profile.CompanyId));
        profile.Change((null, null, null), isStackable: true);
        Assert.Equal((null, true), (profile.LengthCm, profile.IsStackable));
        _ = Assert.Throws<ArgumentException>(() => profile.Change((1m, null, null), isStackable: true));
        _ = Assert.Throws<ArgumentException>(() => profile.Change((1m, 2m, null), isStackable: true));
    }

    [Fact]
    public void ThePickingCart_DefaultsTheBarcode_AndRefusesBadSlotCountsAndStatuses()
    {
        var cart = new PickingCart(Warehouse, " C1 ", barcode: null, 3, WmsCartStatuses.Available, "n");
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        cart.AssignTenant(tenant);
        cart.AssignCompany(company);

        Assert.Equal((Warehouse, "C1", "C1", 3, "available", "n", tenant, company), (cart.WarehouseId, cart.Code, cart.Barcode, cart.SlotCount, cart.Status, cart.Notes, cart.TenantId, cart.CompanyId));
        cart.Change("C2", "B2", 60, WmsCartStatuses.Maintenance, notes: null);
        Assert.Equal(("C2", "B2", 60, "maintenance", null), (cart.Code, cart.Barcode, cart.SlotCount, cart.Status, cart.Notes));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => cart.Change("C", null, 0, WmsCartStatuses.Available, null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => cart.Change("C", null, 61, WmsCartStatuses.Available, null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => cart.Change("C", null, 1, "lost", null));
        Assert.Equal(["available", "in_use", "maintenance"], WmsCartStatuses.All);
    }

    [Fact]
    public void ThePickingCartSlot_CanBeRelabelled()
    {
        var cart = Guid.CreateVersion7();
        var slot = new PickingCartSlot(cart, 2, "C-02", "B-02");
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        slot.AssignTenant(tenant);
        slot.AssignCompany(company);

        slot.Relabel("D-02", "E-02");

        Assert.Equal((cart, 2, "D-02", "E-02", null, tenant, company), (slot.PickingCartId, slot.SlotNumber, slot.SlotCode, slot.Barcode, slot.CurrentWaveOrderId, slot.TenantId, slot.CompanyId));
    }

    [Fact]
    public void ThePackingStation_IsChangedAndRemembersTheScaleWeight()
    {
        var station = new PackingStation(Warehouse, "P1", "Bench", (WmsScaleModes.Manual, null), (null, null), isActive: true);
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        station.AssignTenant(tenant);
        station.AssignCompany(company);

        station.Change("P2", "Bench 2", (WmsScaleModes.NetworkTcp, "scale:4001"), ("Zebra", "Laser"), isActive: false);
        station.RecordScale(1.23456m, Now);

        Assert.Equal((Warehouse, "P2", "Bench 2", "network_tcp", "scale:4001", "Zebra", "Laser", false, 1.235m, Now, tenant, company), (station.WarehouseId, station.Code, station.Name, station.ScaleMode, station.ScaleEndpoint, station.LabelPrinterName, station.DocPrinterName, station.IsActive, station.LastScaleWeightKg, station.LastScaleAt, station.TenantId, station.CompanyId));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => station.Change("P", "N", ("psychic", null), (null, null), isActive: true));
        Assert.Equal(["manual", "serial_bridge", "network_tcp", "theoretical"], WmsScaleModes.All);
    }

    [Theory]
    [InlineData("scale.local:4001", true)]
    [InlineData("10.0.0.5:80", true)]
    [InlineData("scale:1", false)]
    [InlineData("scale:123456", false)]
    [InlineData("no port", false)]
    [InlineData(null, false)]
    public void TheEndpoint_MustBeAHostAndAPort(string? endpoint, bool valid) =>
        Assert.Equal(valid, PackingStationRules.IsEndpoint(endpoint));

    [Theory]
    [InlineData("ST,GS,  1.250kg", "1.25")]
    [InlineData("850 g", "0.85")]
    [InlineData("2,5", "2.5")]
    [InlineData("0.0004 kg", "0")]
    public void TheWeight_IsReadFromTheLine(string line, string expected) =>
        Assert.Equal(decimal.Parse(expected, CultureInfo.InvariantCulture), PackingScaleReader.ParseWeight(line));

    [Fact]
    public void TheWeight_IsNullWhenThereIsNoNumber()
    {
        Assert.Null(PackingScaleReader.ParseWeight("no weight"));
        Assert.Null(PackingScaleReader.ParseWeight(null));
    }

    [Fact]
    public async Task ASerialBridgeReading_IsAvailableOnlyWhileFresh()
    {
        var station = new PackingStation(Warehouse, "P1", "Bench", (WmsScaleModes.SerialBridge, null), (null, null), isActive: true);
        var clock = new Mock<IDateTimeProvider>();
        var reader = new PackingScaleReader(Mock.Of<IRepository<PackingStation>>(), Mock.Of<IPackingScaleClient>(), clock.Object);
        clock.SetupGet(c => c.UtcNow).Returns(Now);

        var never = await reader.ReadAsync(station, CancellationToken.None);
        station.RecordScale(2m, Now.AddSeconds(-10));
        var fresh = await reader.ReadAsync(station, CancellationToken.None);
        station.RecordScale(2m, Now.AddSeconds(-31));
        var stale = await reader.ReadAsync(station, CancellationToken.None);

        Assert.Equal(new ScaleReadingDto("serial_bridge", false, null, null), never);
        Assert.Equal(new ScaleReadingDto("serial_bridge", true, 2m, Now.AddSeconds(-10)), fresh);
        Assert.Equal(new ScaleReadingDto("serial_bridge", false, null, Now.AddSeconds(-31)), stale);
        await Assert.ThrowsAsync<ArgumentNullException>(() => reader.ReadAsync(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ANetworkScale_IsReadLive_AndTheWeightIsRemembered()
    {
        var station = new PackingStation(Warehouse, "P1", "Bench", (WmsScaleModes.NetworkTcp, "scale:4001"), (null, null), isActive: true);
        var stations = new Mock<IRepository<PackingStation>>();
        var client = new Mock<IPackingScaleClient>();
        var clock = new Mock<IDateTimeProvider>();
        clock.SetupGet(c => c.UtcNow).Returns(Now);
        client.SetupSequence(c => c.ReadLineAsync("scale:4001", It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("  3,125 kg")
            .ReturnsAsync("garbage")
            .ReturnsAsync((string?)null);
        var reader = new PackingScaleReader(stations.Object, client.Object, clock.Object);

        var live = await reader.ReadAsync(station, CancellationToken.None);
        var garbage = await reader.ReadAsync(station, CancellationToken.None);
        var silent = await reader.ReadAsync(station, CancellationToken.None);

        Assert.Equal(new ScaleReadingDto("network_tcp", true, 3.125m, Now), live);
        Assert.Equal((3.125m, Now), (station.LastScaleWeightKg, station.LastScaleAt));
        Assert.False(garbage.Available);
        Assert.False(silent.Available);
        stations.Verify(s => s.Update(station), Times.Once);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("not an endpoint")]
    public async Task ANetworkScaleWithoutAValidEndpoint_IsUnavailable_AndATheoreticalOneToo(string? endpoint)
    {
        var network = new PackingStation(Warehouse, "P1", "Bench", (WmsScaleModes.NetworkTcp, endpoint), (null, null), isActive: true);
        var theoretical = new PackingStation(Warehouse, "P2", "Bench", (WmsScaleModes.Theoretical, null), (null, null), isActive: true);
        var client = new Mock<IPackingScaleClient>(MockBehavior.Strict);
        var reader = new PackingScaleReader(Mock.Of<IRepository<PackingStation>>(), client.Object, Mock.Of<IDateTimeProvider>());

        Assert.Equal(new ScaleReadingDto("network_tcp", false, null, null), await reader.ReadAsync(network, CancellationToken.None));
        Assert.Equal(new ScaleReadingDto("theoretical", false, null, null), await reader.ReadAsync(theoretical, CancellationToken.None));
    }

    [Fact]
    public void TheItemProfileReader_ReportsAnItemWithoutProfileAsStackableAndIncomplete()
    {
        var category = Guid.CreateVersion7();
        var item = new StockItem(category, "SKU", "Name");
        var partial = new ItemLogisticsProfile(item.Id, (null, null, null), isStackable: false);

        var bare = ItemProfileReader.Present(item, null);
        var empty = ItemProfileReader.Present(item, partial);

        Assert.Equal((true, false, false), (bare.IsStackable, bare.HasDimensions, bare.HasProfile));
        Assert.Equal((false, false, true), (empty.IsStackable, empty.HasDimensions, empty.HasProfile));
        Assert.Throws<ArgumentNullException>(() => ItemProfileReader.Present(null!, null));
    }

    [Fact]
    public void TheCartRules_CheckTheSlotCountAndTheStatus()
    {
        var tooMany = new CreatePickingCartCommand { Code = new Optional<string?>("C"), SlotCount = new Optional<int?>(61), Status = new Optional<string?>("lost") };
        var fine = new UpdatePickingCartCommand(Guid.CreateVersion7());

        Assert.Equal(["slot_count", "status"], WmsApplicationTests.Fields(f => PickingCartRules.Check(f, tooMany, creating: true)));
        Assert.Empty(WmsApplicationTests.Fields(f => PickingCartRules.Check(f, fine, creating: false)));
        Assert.Throws<ArgumentNullException>(() => PickingCartRules.Check([], null!, creating: true));
    }

    [Fact]
    public void TheStationRules_CheckTheEndpointAndTheScaleMode()
    {
        var bad = new CreatePackingStationCommand { Code = new Optional<string?>("C"), Name = new Optional<string?>("N"), ScaleEndpoint = new Optional<string?>("nope"), ScaleMode = new Optional<string?>("x") };

        Assert.Equal(["scale_mode", "scale_endpoint"], WmsApplicationTests.Fields(f => PackingStationRules.Check(f, bad, creating: true)));
        Assert.Throws<ArgumentNullException>(() => PackingStationRules.Check([], null!, creating: true));
    }
}
