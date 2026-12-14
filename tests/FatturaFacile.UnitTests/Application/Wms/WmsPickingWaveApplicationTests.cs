// <copyright file="WmsPickingWaveApplicationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Application.Wms.Dashboard;
using FatturaFacile.Application.Wms.PickingWaveRules;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.UnitTests.Application.Wms;

public sealed class WmsPickingWaveApplicationTests
{
    private static readonly Guid Warehouse = Guid.CreateVersion7();
    private static readonly DateTime Now = new(2026, 5, 4, 12, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void TheAddressParser_ReadsAJsonObject()
    {
        var parsed = ShippingAddressParser.Parse(/*lang=json,strict*/ "{\"country_code\":\"it\",\"zip\":20100,\"shipping_zone\":\"North\"}");
        var fallback = ShippingAddressParser.Parse(/*lang=json,strict*/ "{\"nation\":\"ch\",\"cap\":\" 8001 \",\"zone\":true,\"postcode\":false}");
        var nested = ShippingAddressParser.Parse(/*lang=json,strict*/ "{\"country\":{\"name\":\"x\"},\"postal_code\":null}");

        Assert.Equal(new ParsedAddress("IT", "20100", "North"), parsed);
        Assert.Equal(new ParsedAddress("CH", "8001", "1"), fallback);
        Assert.Equal(ParsedAddress.Empty, nested);
    }

    [Fact]
    public void TheAddressParser_ReadsFreeTextAndIgnoresAnythingElse()
    {
        Assert.Equal(new ParsedAddress("IT", "20100", null), ShippingAddressParser.Parse("Via Roma 1, 20100 Milano IT"));
        Assert.Equal(new ParsedAddress("DE", "1234", null), ShippingAddressParser.Parse("  Strasse 5 1234 de  "));
        Assert.Equal(new ParsedAddress(null, null, null), ShippingAddressParser.Parse("123"));
        Assert.Equal(new ParsedAddress(null, "12345", null), ShippingAddressParser.Parse("{broken 12345"));
        Assert.Equal(ParsedAddress.Empty, ShippingAddressParser.Parse("[1,2]"));
        Assert.Equal(ParsedAddress.Empty, ShippingAddressParser.Parse(null));
        Assert.Equal(ParsedAddress.Empty, ShippingAddressParser.Parse("   "));
    }

    [Fact]
    public void TheAddressParser_MatchesTheDestinationCriteria()
    {
        const string Milan = /*lang=json,strict*/ "{\"country\":\"IT\",\"postal_code\":\"20100\",\"zone\":\"North\"}";
        const string Zurich = "Bahnhofstrasse 1, 8001 Zurich CH";

        Assert.True(ShippingAddressParser.Matches(null, [], [], null));
        Assert.True(ShippingAddressParser.Matches(Milan, ["it"], ["20"], "north"));
        Assert.False(ShippingAddressParser.Matches(Milan, ["CH"], [], null));
        Assert.False(ShippingAddressParser.Matches(null, ["CH"], [], null));
        Assert.False(ShippingAddressParser.Matches(Milan, [], ["80"], null));
        Assert.False(ShippingAddressParser.Matches(Milan, [], [string.Empty], null));
        Assert.False(ShippingAddressParser.Matches(null, [], ["80"], null));
        Assert.False(ShippingAddressParser.Matches(Milan, [], [], "South"));
        Assert.True(ShippingAddressParser.Matches(Zurich, [], [], "ch"));
        Assert.False(ShippingAddressParser.Matches(null, [], [], "ch"));
        Assert.Throws<ArgumentNullException>(() => ShippingAddressParser.Matches(Milan, null!, [], null));
        Assert.Throws<ArgumentNullException>(() => ShippingAddressParser.Matches(Milan, [], null!, null));
    }

    [Fact]
    public void TheStock_SuppliesWhatTheOrderReservedAndWhatIsFree()
    {
        var product = Guid.CreateVersion7();
        var other = Guid.CreateVersion7();
        var stockItem = StockItemOf("SKU-1", weight: null, net: 1.5m);
        var stock = new PickingWaveStock(
            new Dictionary<Guid, StockItem> { [product] = stockItem },
            new Dictionary<Guid, decimal> { [stockItem.Id] = 5m });
        var reserved = Line(product, 4m, reserved: 3m);
        var plain = Line(product, 4m);
        var unstocked = Line(other, 2m, reserved: 1m);
        var delivered = Line(product, 2m, delivered: 5m);

        var first = stock.Supply([reserved]);
        var second = stock.Supply([plain]);
        var third = stock.Supply([unstocked]);
        var fourth = stock.Supply([delivered]);

        Assert.Equal((4m, 1), (first.Units, first.Lines));
        Assert.Empty(first.Shortages);
        Assert.Equal((4m, 1), (second.Units, second.Lines));
        Assert.Equal((1m, 1), (third.Units, third.Lines));
        var shortage = Assert.Single(third.Shortages);
        Assert.Equal(("1.0000", null, other), (shortage.Quantity, shortage.Sku, shortage.ProductId));
        Assert.Equal((0m, 0), (fourth.Units, fourth.Lines));
        Assert.Empty(fourth.Shortages);
        Assert.Throws<ArgumentNullException>(() => stock.Supply(null!));
        Assert.Throws<ArgumentNullException>(() => new PickingWaveStock(null!, new Dictionary<Guid, decimal>()));
        Assert.Throws<ArgumentNullException>(() => new PickingWaveStock(new Dictionary<Guid, StockItem>(), null!));
    }

    [Fact]
    public void TheStock_ReportsTheUnitWeightAndTheOpenQuantity()
    {
        var gross = Guid.CreateVersion7();
        var net = Guid.CreateVersion7();
        var none = Guid.CreateVersion7();
        var stock = new PickingWaveStock(
            new Dictionary<Guid, StockItem> { [gross] = StockItemOf("G", 2m, 1m), [net] = StockItemOf("N", 0m, 0.75m), [none] = StockItemOf("Z", null, null) },
            new Dictionary<Guid, decimal>());

        Assert.Equal(2m, stock.UnitWeight(gross));
        Assert.Equal(0.75m, stock.UnitWeight(net));
        Assert.Equal(0m, stock.UnitWeight(none));
        Assert.Equal(0m, stock.UnitWeight(Guid.CreateVersion7()));
        Assert.Equal(3m, PickingWaveStock.OpenQuantity(Line(gross, 5m, delivered: 2m)));
        Assert.Equal(0m, PickingWaveStock.OpenQuantity(Line(gross, 1m, delivered: 4m)));
        Assert.Throws<ArgumentNullException>(() => PickingWaveStock.OpenQuantity(null!));
    }

    [Fact]
    public void TheTermsBuilder_UsesTheDefaultsForANewRule()
    {
        var carrier = Guid.CreateVersion7();
        var minimal = PickingWaveRuleTermsBuilder.ForNew(new CreatePickingWaveRuleCommand { Name = new Optional<string?>("Name"), Code = new Optional<string?>("C-1") });
        var full = PickingWaveRuleTermsBuilder.ForNew(new CreatePickingWaveRuleCommand
        {
            Name = new Optional<string?>("Name"),
            Code = new Optional<string?>("C-1"),
            IsActive = new Optional<bool?>(false),
            Priority = new Optional<int?>(4),
            CarrierIds = new Optional<IReadOnlyList<string>?>([carrier.ToString()]),
            CutoffTime = new Optional<string?>("07:45"),
            DeliveryPriority = new Optional<string?>("economy"),
            CountryCodes = new Optional<IReadOnlyList<string>?>(["IT"]),
            PostalCodePrefixes = new Optional<IReadOnlyList<string>?>(["20"]),
            SingleLineOnly = new Optional<bool?>(true),
            AutoRelease = new Optional<bool?>(true),
            DefaultPickingStrategy = new Optional<string?>("batch"),
        });

        Assert.Equal((true, 100, "all", "wave", false, false), (minimal.IsActive, minimal.Priority, minimal.DeliveryPriority, minimal.DefaultPickingStrategy, minimal.SingleLineOnly, minimal.AutoRelease));
        Assert.Empty(minimal.CarrierIds);
        Assert.Null(minimal.CutoffTime);
        Assert.Equal((false, 4, "economy", "batch", true, true), (full.IsActive, full.Priority, full.DeliveryPriority, full.DefaultPickingStrategy, full.SingleLineOnly, full.AutoRelease));
        Assert.Equal([carrier], full.CarrierIds);
        Assert.Equal(new TimeOnly(7, 45), full.CutoffTime);
        Assert.Throws<ArgumentNullException>(() => PickingWaveRuleTermsBuilder.ForNew(null!));
    }

    [Fact]
    public void TheTermsBuilder_KeepsTheValuesOfARuleThatAreNotSent()
    {
        var carrier = Guid.CreateVersion7();
        var rule = new PickingWaveRule(Warehouse, new PickingWaveRuleTerms
        {
            Name = "Rule",
            Code = "R-1",
            CarrierIds = [carrier],
            CutoffTime = new TimeOnly(10, 0),
            ShippingZone = "North",
            CountryCodes = ["IT"],
            PostalCodePrefixes = ["20"],
            MaxOrdersPerWave = 5,
            MaxLinesPerWave = 6,
            MaxTotalWeightKg = 7m,
            Notes = "Keep",
        });

        var untouched = PickingWaveRuleTermsBuilder.ForChange(new UpdatePickingWaveRuleCommand(rule.Id), rule);
        var cleared = PickingWaveRuleTermsBuilder.ForChange(
            new UpdatePickingWaveRuleCommand(rule.Id)
            {
                CarrierIds = new Optional<IReadOnlyList<string>?>(value: null),
                CutoffTime = new Optional<string?>(value: null),
                ShippingZone = new Optional<string?>(value: null),
                CountryCodes = new Optional<IReadOnlyList<string>?>(value: null),
                PostalCodePrefixes = new Optional<IReadOnlyList<string>?>(value: null),
                MaxOrdersPerWave = new Optional<int?>(value: null),
                MaxLinesPerWave = new Optional<int?>(value: null),
                MaxTotalWeightKg = new Optional<decimal?>(value: null),
                Notes = new Optional<string?>(value: null),
            },
            rule);

        Assert.Equal(("Rule", "R-1", "North", 5, 6, 7m, "Keep"), (untouched.Name, untouched.Code, untouched.ShippingZone, untouched.MaxOrdersPerWave, untouched.MaxLinesPerWave, untouched.MaxTotalWeightKg, untouched.Notes));
        Assert.Equal([carrier], untouched.CarrierIds);
        Assert.Equal(["IT"], untouched.CountryCodes);
        Assert.Equal(["20"], untouched.PostalCodePrefixes);
        Assert.Equal(new TimeOnly(10, 0), untouched.CutoffTime);
        Assert.Empty(cleared.CarrierIds);
        Assert.Empty(cleared.CountryCodes);
        Assert.Empty(cleared.PostalCodePrefixes);
        Assert.All(new object?[] { cleared.CutoffTime, cleared.ShippingZone, cleared.MaxOrdersPerWave, cleared.MaxLinesPerWave, cleared.MaxTotalWeightKg, cleared.Notes }, Assert.Null);
        Assert.Throws<ArgumentNullException>(() => PickingWaveRuleTermsBuilder.ForChange(null!, rule));
        Assert.Throws<ArgumentNullException>(() => PickingWaveRuleTermsBuilder.ForChange(new UpdatePickingWaveRuleCommand(rule.Id), null!));
    }

    [Fact]
    public void TheDockBays_ShowTheCarrierAtTheDoorAndTheNextBooking()
    {
        var busy = new DockDoor(Warehouse, "A", "Busy", WmsDockDirections.Both, isActive: true, notes: null);
        var idle = new DockDoor(Warehouse, "B", null, WmsDockDirections.Inbound, isActive: true, notes: null);
        var closed = new DockDoor(Warehouse, "C", null, WmsDockDirections.Both, isActive: false, notes: null);
        var current = Appointment(busy, Now.AddHours(-1), Now.AddHours(1), "Here");
        current.CheckIn(Now.AddMinutes(-50));
        var past = Appointment(busy, Now.AddHours(-5), Now.AddHours(-4), "Gone");
        var next = Appointment(busy, Now.AddHours(2), Now.AddHours(3), "Soon");
        var queued = Appointment(idle, Now.AddHours(4), Now.AddHours(5), "Later");

        var bays = DockBaysReader.Present([busy, idle, closed], [past, queued, next, current], Now);

        Assert.Equal((1, 1, 1, 3), (bays.Totals.Free, bays.Totals.Occupied, bays.Totals.Blocked, bays.Totals.Total));
        Assert.Equal(["occupied", "free", "blocked"], bays.Doors.Select(d => d.Status));
        var first = bays.Doors[0];
        Assert.Equal(("Here", Now.AddMinutes(-50)), (first.Current!.CarrierName, first.Current.Since));
        Assert.Equal(("Soon", Now.AddHours(2)), (first.Next!.CarrierName, first.Next.StartsAt));
        Assert.Null(bays.Doors[1].Current);
        Assert.Equal("Later", bays.Doors[1].Next!.CarrierName);
        Assert.Null(bays.Doors[2].Next);
    }

    [Fact]
    public void TheDockUtilization_ClipsTheBookingsToThePeriodAndCapsTheRatio()
    {
        var first = new DockDoor(Warehouse, "A", null, WmsDockDirections.Both, isActive: true, notes: null);
        var second = new DockDoor(Warehouse, "B", null, WmsDockDirections.Both, isActive: true, notes: null);
        var closed = new DockDoor(Warehouse, "C", null, WmsDockDirections.Both, isActive: false, notes: null);
        var period = new DockPeriod(Now.Date, Now, 1);
        var inside = Appointment(first, Now.Date.AddHours(2), Now.Date.AddHours(4), "Inside");
        var clipped = Appointment(first, Now.Date.AddHours(-1), Now.Date.AddHours(1), "Clipped");
        var running = Appointment(second, Now.AddHours(-1), Now.AddHours(5), "Running");
        var outside = Appointment(second, Now.AddHours(1), Now.AddHours(2), "Outside");

        var utilization = DockBaysReader.PresentUtilization([first, second, closed], [inside, clipped, running, outside], period, 8);
        var overloaded = DockBaysReader.PresentUtilization([first], [Appointment(first, Now.Date.AddHours(-3), Now.AddHours(8), "Long")], period, 1);
        var noHours = DockBaysReader.PresentUtilization([first], [inside], period, 0);

        Assert.Equal(["A", "B"], utilization.Doors.Select(d => d.Code));
        Assert.Equal(["3.00", "1.00"], utilization.Doors.Select(d => d.BookedHours));
        Assert.Equal(["37.50", "12.50"], utilization.Doors.Select(d => d.UtilizationPercent));
        Assert.Equal("25.00", utilization.OverallPercent);
        Assert.Equal("100.00", overloaded.OverallPercent);
        Assert.Equal("0.00", noHours.OverallPercent);
        Assert.Equal("0.00", noHours.Doors[0].UtilizationPercent);
    }

    [Fact]
    public void TheNewErrors_CarryTheirCodesAndFields()
    {
        Assert.Equal(WmsErrors.PickingWaveRuleNotFoundCode, WmsErrors.PickingWaveRuleNotFound().Code);
        Assert.Equal(WmsErrors.PickingWaveRuleInactiveCode, WmsErrors.PickingWaveRuleInactive().Code);
        Assert.Equal(WmsErrors.DockAppointmentNotFoundCode, WmsErrors.DockAppointmentNotFound().Code);
        Assert.Equal(("id", WmsErrors.DockDoorInUseCode), (WmsErrors.DockDoorInUse().Field, WmsErrors.DockDoorInUse().Code));
        Assert.Equal(("direction", WmsErrors.DockDirectionInUseCode), (WmsErrors.DockDirectionInUse().Field, WmsErrors.DockDirectionInUse().Code));
        Assert.Equal(("status", WmsErrors.DockNotEditableCode), (WmsErrors.DockNotEditable("completed").Field, WmsErrors.DockNotEditable("completed").Code));
        Assert.Equal(("dock_door_id", WmsErrors.DockDoorInactiveCode), (WmsErrors.DockDoorInactive("D1").Field, WmsErrors.DockDoorInactive("D1").Code));
        Assert.Equal(("direction", WmsErrors.DockDoorDirectionCode), (WmsErrors.DockDoorDirection("D1", "outbound").Field, WmsErrors.DockDoorDirection("D1", "outbound").Code));
        Assert.Equal(("ends_at", WmsErrors.DockEndsBeforeStartCode), (WmsErrors.DockEndsBeforeStart().Field, WmsErrors.DockEndsBeforeStart().Code));
        Assert.Equal(("status", WmsErrors.DockNotDeletableCode), (WmsErrors.DockNotDeletable("completed").Field, WmsErrors.DockNotDeletable("completed").Code));
        Assert.Equal(("status", WmsErrors.DockInvalidTransitionCode), (WmsErrors.DockInvalidTransition("cancelled").Field, WmsErrors.DockInvalidTransition("cancelled").Code));
        Assert.Equal(("status", WmsErrors.DockNoShowTooEarlyCode), (WmsErrors.DockNoShowTooEarly().Field, WmsErrors.DockNoShowTooEarly().Code));
        var conflict = WmsErrors.DockConflict("D1", new DateTime(2026, 5, 4, 8, 0, 0, DateTimeKind.Utc), new DateTime(2026, 5, 4, 9, 30, 0, DateTimeKind.Utc));
        Assert.Equal(("starts_at", "2026-05-04 08:00", "2026-05-04 09:30"), (conflict.Field, conflict.Parameters!["from"], conflict.Parameters["to"]));
    }

    private static StockItem StockItemOf(string sku, decimal? weight, decimal? net)
    {
        var item = new StockItem(Guid.CreateVersion7(), sku, "Item " + sku);
        item.SetCostAndSize(1m, 1m, weight, null);
        item.SetLogistics(new StockItemLogistics(null, null, null, net, null, null, null, null));
        return item;
    }

    private static SalesOrderItem Line(Guid product, decimal quantity, decimal delivered = 0m, decimal reserved = 0m)
    {
        var item = new SalesOrderItem(Guid.CreateVersion7(), "Line", quantity, 1m, 8.1m);
        item.SetProduct(product);
        item.SetFulfillment(delivered, reserved, 0m);
        return item;
    }

    private static DockAppointment Appointment(DockDoor door, DateTime start, DateTime end, string carrier) =>
        new(door.Id, door.WarehouseId, new DockAppointmentSlot { CarrierName = carrier, Direction = WmsDockDirections.Inbound, StartsAt = start, EndsAt = end });
}
