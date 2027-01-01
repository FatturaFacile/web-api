// <copyright file="DockSchedulingTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

public static class DockSchedulingTestSupport
{
    public const string Root = "/api/v1/dock-scheduling";

    public const string Public = "/api/v1/public";

    public const string Signature = "data:image/png;base64,iVBORw0KGgo=";

    public static Task<DockSchedulingWorld> SeedDockWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedCoreAsync(factory, label);
    }

    /// <summary>A weekday at least three days ahead, so that every slot of the day is in the future.</summary>
    /// <param name="skip">The number of weekdays to skip.</param>
    /// <returns>The day.</returns>
    public static DateOnly WorkingDay(int skip = 0)
    {
        var day = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(3);
        var left = skip;
        while (day.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday || left-- > 0)
        {
            day = day.AddDays(1);
        }

        return day;
    }

    /// <summary>07:00 UTC is 08:00 or 09:00 in Zurich: inside the default opening hours in both seasons.</summary>
    /// <param name="day">The day.</param>
    /// <param name="utcHour">The hour in UTC.</param>
    /// <returns>The instant.</returns>
    public static string At(this DateOnly day, int utcHour = 7) => string.Create(CultureInfo.InvariantCulture, $"{day:yyyy-MM-dd}T{utcHour:00}:00:00Z");

    public static Task<JsonElement> CreateDockAsync(this HttpClient client, Guid warehouseId, string code, string dockType = "hydraulic_ramp") =>
        client.CreateAsync(Root + "/docks", new { warehouse_id = warehouseId, code, name = "Dock " + code, dock_type = dockType, hourly_capacity_pallets = 40 });

    public static Task<JsonElement> BookAsync(this HttpClient client, string dockId, string? start, int pallets = 10) =>
        client.CreateAsync(Root + "/appointments", new
        {
            loading_dock_id = dockId,
            scheduled_start_at = start,
            reference_type = "manual",
            reference_number = "REF-1",
            pallet_count = pallets,
            carrier_company_name = "Rossi Trasporti",
            tractor_plate = "TI 12345",
            driver_name = "Mario",
            driver_phone = "+41790000000",
            driver_language = "it",
        });

    public static object KioskBody(string qrCode, bool ppe = true, string version = "DLGS81-SUVA-2026.1") => new
    {
        qr_code = qrCode,
        locale = "it",
        safety_rules_version = version,
        signature_data = Signature,
        ppe = new Dictionary<string, bool>(StringComparer.Ordinal) { ["hi_vis_vest"] = true, ["safety_shoes"] = true, ["helmet"] = ppe },
        kiosk_id = "K1",
    };

    public static Task<JsonElement> SendOkAsync(this HttpClient client, HttpMethod method, string path, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SendCoreAsync(client, method, path, body);
    }

    public static Task<string?> RefusalAsync(this HttpClient client, HttpMethod method, string path, System.Net.HttpStatusCode expected, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return RefusalCoreAsync(client, method, path, expected, body);
    }

    private static async Task<DockSchedulingWorld> SeedCoreAsync(ApiFactory factory, string label)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        var (tenantId, emails) = await factory.InGlobalScopeAsync(async context =>
        {
            var tenant = await TestData.AddTenantAsync(context, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(context, $"Foreign {label} {suffix}");
            var users = new[]
            {
                (Name: "owner", Role: TenantRoles.Owner, Tenant: tenant.Id),
                (Name: "operator", Role: "operator", Tenant: tenant.Id),
                (Name: "reader", Role: TenantRoles.AccountantReadonly, Tenant: tenant.Id),
                (Name: "foreign", Role: TenantRoles.Owner, Tenant: foreign.Id),
            };
            var made = new List<string>();
            foreach (var (name, role, id) in users)
            {
                var user = await TestData.AddUserAsync(context, $"{name}-{suffix}@dock.test", activeTenantId: id);
                _ = await TestData.AddMembershipAsync(context, id, user.Id, role);
                made.Add(user.Email!);
            }

            return (tenant.Id, made);
        });
        var warehouseId = await factory.AddWarehouseAsync(tenantId, "Lugano", primary: true, city: "Lugano");
        return new DockSchedulingWorld(tenantId, warehouseId, emails[0], emails[1], emails[2], emails[3]);
    }

    private static async Task<JsonElement> SendCoreAsync(HttpClient client, HttpMethod method, string path, object? body)
    {
        using var request = new HttpRequestMessage(method, path) { Content = body is null ? null : JsonContent.Create(body) };
        using var response = await client.SendAsync(request);
        var json = await response.ReadJsonAsync();
        Assert.True(response.IsSuccessStatusCode, json.ToString());
        return json.GetProperty("data").Clone();
    }

    private static async Task<string?> RefusalCoreAsync(HttpClient client, HttpMethod method, string path, System.Net.HttpStatusCode expected, object? body)
    {
        using var request = new HttpRequestMessage(method, path) { Content = body is null ? null : JsonContent.Create(body) };
        using var response = await client.SendAsync(request);
        var json = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, string.Create(CultureInfo.InvariantCulture, $"{(int)response.StatusCode}: {json}"));
        return json.TryGetProperty("code", out var code) ? code.GetString() : null;
    }
}
