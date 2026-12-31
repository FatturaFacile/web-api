// <copyright file="DockSchedulingVisitTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.DockSchedulingTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class DockSchedulingVisitTests(DockSchedulingFactory factory) : IClassFixture<DockSchedulingFactory>
{
    [Fact]
    public async Task Carrier_ConfirmsASlotAndGetsThePass()
    {
        var world = await factory.SeedDockWorldAsync("Portal");
        using var owner = await factory.CreateBearerClientAsync(world.Owner);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var dock = (await owner.CreateDockAsync(world.WarehouseId, "D1")).Id();
        var booking = await owner.BookAsync(dock, start: null);
        var link = $"{Public}/dock-booking/{booking.GetProperty("booking_link").GetProperty("token").GetString()}";

        Assert.Equal("dock_booking_not_confirmed", await anonymous.RefusalAsync(HttpMethod.Get, link + "/pass", HttpStatusCode.Conflict));
        var page = await anonymous.SendOkAsync(HttpMethod.Get, link);
        var slot = page.GetProperty("slots")[0];
        var body = new { slot_start = slot.GetProperty("start").GetString(), tractor_plate = "TI 999", driver_name = "Anna", driver_phone = "+41", driver_language = "pl" };
        var pass = await anonymous.SendOkAsync(HttpMethod.Post, link + "/confirm", body);

        Assert.StartsWith("<svg", pass.GetProperty("qr_svg").GetString(), StringComparison.Ordinal);
        Assert.Equal(3, pass.GetProperty("instructions").GetArrayLength());
        Assert.Equal("confirmed", (await anonymous.SendOkAsync(HttpMethod.Get, link + "/pass")).GetProperty("status").GetString());
        Assert.True((await anonymous.SendOkAsync(HttpMethod.Get, $"{link}?date={WorkingDay():yyyy-MM-dd}")).GetProperty("confirmed").GetBoolean());
        _ = await anonymous.RefusalAsync(HttpMethod.Post, link + "/confirm", HttpStatusCode.UnprocessableEntity, new { });
        Assert.Equal("slot_unavailable", await anonymous.RefusalAsync(HttpMethod.Post, link + "/confirm", HttpStatusCode.Conflict, new { slot_start = WorkingDay().At(1), tractor_plate = "X", driver_name = "A", driver_phone = "1", driver_language = "en" }));
        _ = await owner.SendOkAsync(HttpMethod.Post, $"{Root}/appointments/{booking.Id()}/cancel", new { });
        Assert.Equal("link_invalid", await anonymous.RefusalAsync(HttpMethod.Get, link, HttpStatusCode.NotFound));
    }

    [Theory]
    [InlineData("it", "it")]
    [InlineData("pl", "pl")]
    [InlineData("ro-RO", "ro")]
    [InlineData("es", "en")]
    public async Task Dictionary_ServesTheDriverLanguages(string asked, string served)
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var data = await anonymous.SendOkAsync(HttpMethod.Get, $"{Public}/dock-scheduling/dictionary?locale={asked}&scope=kiosk");

        Assert.Equal(served, data.GetProperty("locale").GetString());
        Assert.Equal("kiosk", data.GetProperty("scope").GetString());
        Assert.NotEmpty(data.GetProperty("texts").EnumerateObject());
    }

    [Fact]
    public async Task Truck_GoesFromTheGateToTheExitAndGetsACertificate()
    {
        var world = await factory.SeedDockWorldAsync("Visit");
        using var owner = await factory.CreateBearerClientAsync(world.Owner);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var dock = (await owner.CreateDockAsync(world.WarehouseId, "D1")).Id();
        var booking = await owner.BookAsync(dock, WorkingDay().At());
        var qr = booking.GetProperty("qr_access_code").GetString()!;
        var yard = $"{Root}/yard/{booking.Id()}";

        Assert.Equal("not_waiting_in_yard", await owner.RefusalAsync(HttpMethod.Post, yard + "/call-to-dock", HttpStatusCode.Conflict, new { }));
        var found = await anonymous.SendOkAsync(HttpMethod.Post, Public + "/dock-kiosk/lookup", new { reference = booking.GetProperty("booking_reference").GetString(), plate = "ti12345" });
        Assert.True(found.GetProperty("can_check_in").GetBoolean());
        Assert.Equal("booking_not_found", await anonymous.RefusalAsync(HttpMethod.Post, Public + "/dock-kiosk/lookup", HttpStatusCode.NotFound, new { qr_code = "DK-NONE.00" }));
        Assert.Equal("ppe_incomplete", await anonymous.RefusalAsync(HttpMethod.Post, Public + "/dock-kiosk/check-in", HttpStatusCode.UnprocessableEntity, KioskBody(qr, ppe: false)));
        Assert.Equal("safety_rules_outdated", await anonymous.RefusalAsync(HttpMethod.Post, Public + "/dock-kiosk/check-in", HttpStatusCode.UnprocessableEntity, KioskBody(qr, version: "OLD")));
        var checkedIn = await anonymous.SendOkAsync(HttpMethod.Post, Public + "/dock-kiosk/check-in", KioskBody(qr));
        Assert.Equal("P01", checkedIn.GetProperty("waiting_bay").GetString());
        Assert.Equal("already_checked_in", await anonymous.RefusalAsync(HttpMethod.Post, Public + "/dock-kiosk/check-in", HttpStatusCode.Conflict, KioskBody(qr)));

        var board = await owner.SendOkAsync(HttpMethod.Get, Root + "/yard/board");
        Assert.Equal(1, board.GetProperty("kpis").GetProperty("waiting_count").GetInt32());
        Assert.Equal("not_called_to_dock", await owner.RefusalAsync(HttpMethod.Post, yard + "/start-operations", HttpStatusCode.Conflict));
        var called = await owner.SendOkAsync(HttpMethod.Post, yard + "/call-to-dock", new { channels = new[] { "sms", "whatsapp", "display" } });
        Assert.Equal("called_to_dock", called.GetProperty("status").GetString());
        Assert.Equal(1, (await owner.SendOkAsync(HttpMethod.Get, Root + "/yard-display")).GetProperty("calls").GetArrayLength());
        Assert.Equal("operations_not_started", await owner.RefusalAsync(HttpMethod.Post, yard + "/complete-operations", HttpStatusCode.Conflict));
        _ = await owner.SendOkAsync(HttpMethod.Post, yard + "/start-operations");
        Assert.Equal("operations_not_completed", await owner.RefusalAsync(HttpMethod.Post, yard + "/gate-exit", HttpStatusCode.Conflict));
        _ = await owner.SendOkAsync(HttpMethod.Post, yard + "/complete-operations");
        _ = await owner.SendOkAsync(HttpMethod.Post, yard + "/gate-exit");

        var records = await owner.SendOkAsync(HttpMethod.Get, $"{Root}/dwell-records?carrier=rossi&liability=within_grace_period");
        Assert.Equal(1, records.GetArrayLength());
        Assert.True(records[0].GetProperty("chain_valid").GetBoolean());
        var kpis = await owner.SendOkAsync(HttpMethod.Get, Root + "/dwell-records/kpis");
        Assert.Equal(1, kpis.GetProperty("total_records").GetInt32());
        var certificate = await owner.SendOkAsync(HttpMethod.Get, $"{Root}/dwell-records/{booking.Id()}/certificate");
        Assert.Equal(5, certificate.GetProperty("milestones").GetArrayLength());
        Assert.StartsWith("DTC-", certificate.GetProperty("certificate_number").GetString(), StringComparison.Ordinal);
        _ = await owner.RefusalAsync(HttpMethod.Post, yard + "/force-majeure", HttpStatusCode.UnprocessableEntity, new { });
        var forced = await owner.SendOkAsync(HttpMethod.Post, yard + "/force-majeure", new { reason = "Snow" });
        Assert.Equal("force_majeure", forced.GetProperty("liability_classification").GetString());
    }
}
