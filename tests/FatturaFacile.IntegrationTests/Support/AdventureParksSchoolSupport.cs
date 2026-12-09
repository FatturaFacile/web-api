// <copyright file="AdventureParksSchoolSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Helpers for the school bookings of the adventure parks.
/// </summary>
public static class AdventureParksSchoolSupport
{
    /// <summary>The route of the school bookings.</summary>
    public const string Bookings = AdventureParksTestSupport.Root + "/school-bookings";

    /// <summary>Gets the identifiers of the workshops a client sees, by code.</summary>
    /// <param name="client">The client.</param>
    /// <returns>The identifiers.</returns>
    public static Task<IReadOnlyDictionary<string, string>> WorkshopIdsAsync(this HttpClient client)
    {
        ArgumentNullException.ThrowIfNull(client);
        return ReadWorkshopIdsAsync(client);
    }

    /// <summary>Builds a valid body of a school booking.</summary>
    /// <param name="day">The day of the visit.</param>
    /// <param name="workshopIds">The workshops.</param>
    /// <param name="overrides">Fields to add or replace.</param>
    /// <returns>The body.</returns>
    public static IDictionary<string, object?> SchoolBody(DateOnly day, string[] workshopIds, params (string Key, object? Value)[] overrides)
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["institute_name"] = "Scuola Primaria Manzoni",
            ["mechanographic_code"] = "MIEE12345A",
            ["ipa_office_code"] = "UF1234",
            ["cig_code"] = "ABCDE12345",
            ["cup_code"] = "J12B34567890001",
            ["visit_date"] = day.Iso(),
            ["start_time"] = "09:00",
            ["end_time"] = "13:00",
            ["workshop_ids"] = workshopIds,
            ["paying_students"] = 20,
            ["disabled_students"] = 1,
            ["accompanying_teachers"] = 3,
        };
        foreach (var (key, value) in overrides)
        {
            body[key] = value;
        }

        return body;
    }

    /// <summary>Creates a school booking and returns it.</summary>
    /// <param name="client">The client of a manager.</param>
    /// <param name="day">The day of the visit.</param>
    /// <param name="workshopIds">The workshops.</param>
    /// <param name="overrides">Fields to add or replace.</param>
    /// <returns>The created booking.</returns>
    public static Task<JsonElement> CreateSchoolBookingAsync(this HttpClient client, DateOnly day, string[] workshopIds, params (string Key, object? Value)[] overrides)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.CreateAsync(Bookings, SchoolBody(day, workshopIds, overrides));
    }

    /// <summary>Posts a state change or an action of a school booking.</summary>
    /// <param name="client">The client.</param>
    /// <param name="id">The booking.</param>
    /// <param name="action">The action segment, such as "confirm".</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> SchoolActionAsync(this HttpClient client, string id, string action)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{Bookings}/{id}/{action}", new { });
    }

    private static async Task<IReadOnlyDictionary<string, string>> ReadWorkshopIdsAsync(HttpClient client)
    {
        using var response = await client.GetAtAsync(AdventureParksTestSupport.Root + "/workshops");
        var body = await response.ReadJsonAsync();
        return body.GetProperty("data").EnumerateArray().ToDictionary(w => w.GetProperty("code").GetString()!, w => w.GetProperty("id").GetString()!, StringComparer.Ordinal);
    }
}
