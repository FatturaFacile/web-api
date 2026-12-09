// <copyright file="AdventureParksTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Seeding and request helpers shared by the adventure parks HTTP tests.
/// </summary>
public static class AdventureParksTestSupport
{
    /// <summary>The route of the module.</summary>
    public const string Root = "/api/v1/adventure-parks";

    /// <summary>Seeds a park with its people.</summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="label">A label of the world.</param>
    /// <returns>The world.</returns>
    public static Task<AdventureParksWorld> SeedAdventureParksWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async context =>
        {
            var tenant = await TestData.AddTenantAsync(context, $"{label} {suffix}");
            var foreign = await TestData.AddTenantAsync(context, $"Foreign {label} {suffix}");
            var roles = new (string Name, string Role, string[] Permissions)[]
            {
                ("owner", TenantRoles.Owner, []),
                ("manager", "manager", []),
                ("operator", "operator", []),
                ("reader", TenantRoles.AccountantReadonly, []),
                ("member", TenantRoles.Member, []),
                ("denied", "manager", ["deny:adventure_parks"]),
                ("granted", TenantRoles.Member, ["adventure_parks.write"]),
            };
            var emails = new List<string>();
            foreach (var (name, role, permissions) in roles)
            {
                var user = await TestData.AddUserAsync(context, $"{name}-{suffix}@park.test", activeTenantId: tenant.Id);
                _ = await TestData.AddMembershipAsync(context, tenant.Id, user.Id, role, permissions);
                emails.Add(user.Email!);
            }

            var other = await TestData.AddUserAsync(context, $"foreign-{suffix}@park.test", activeTenantId: foreign.Id);
            _ = await TestData.AddMembershipAsync(context, foreign.Id, other.Id, TenantRoles.Owner);
            return new AdventureParksWorld(tenant.Id, foreign.Id, emails[0], emails[1], emails[2], emails[3], emails[4], emails[5], emails[6], other.Email!);
        });
    }

    /// <summary>Gets today as the API sees it.</summary>
    /// <returns>The day.</returns>
    public static DateOnly Today() => DateOnly.FromDateTime(DateTime.UtcNow);

    /// <summary>Formats a day as the API reads it.</summary>
    /// <param name="day">The day.</param>
    /// <returns>The text.</returns>
    public static string Iso(this DateOnly day) => day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>Builds a valid item.</summary>
    /// <param name="serial">The serial code.</param>
    /// <param name="overrides">Fields to add or replace.</param>
    /// <returns>The body.</returns>
    public static IDictionary<string, object?> PpeBody(string serial, params (string Key, object? Value)[] overrides)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["serial_code"] = serial,
            ["category"] = "HELMET",
            ["manufacturer_max_lifespan_date"] = "2099-01-01",
        };
        foreach (var (key, value) in overrides)
        {
            body[key] = value;
        }

        return body;
    }

    /// <summary>Creates an item and returns it.</summary>
    /// <param name="client">The client.</param>
    /// <param name="body">The body.</param>
    /// <returns>The created item.</returns>
    public static Task<JsonElement> CreatePpeAsync(this HttpClient client, IDictionary<string, object?> body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.CreateAsync(Root + "/ppe", body);
    }

    /// <summary>Gets the serial codes of a list answer.</summary>
    /// <param name="body">The answer.</param>
    /// <returns>The serial codes in order.</returns>
    public static string[] Serials(this JsonElement body) => body.Strings("serial_code");

    /// <summary>Gets the code of a problem.</summary>
    /// <param name="response">The response.</param>
    /// <returns>The code.</returns>
    public static Task<string> ProblemCodeAsync(this HttpResponseMessage response)
    {
        ArgumentNullException.ThrowIfNull(response);
        return ReadCodeAsync(response);
    }

    /// <summary>Gets a workshop of a list answer by its code.</summary>
    /// <param name="body">The answer.</param>
    /// <param name="code">The code.</param>
    /// <returns>The workshop.</returns>
    public static JsonElement Workshop(this JsonElement body, string code) =>
        body.GetProperty("data").EnumerateArray().Single(w => string.Equals(w.GetProperty("code").GetString(), code, StringComparison.Ordinal));

    private static async Task<string> ReadCodeAsync(HttpResponseMessage response) =>
        (await response.ReadJsonAsync()).GetProperty("code").GetString()!;
}
