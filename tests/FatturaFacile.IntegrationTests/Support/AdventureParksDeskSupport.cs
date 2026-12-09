// <copyright file="AdventureParksDeskSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.AdventureParks;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Request and seeding helpers of the slots, the bookings and the dressing desk.
/// </summary>
public static class AdventureParksDeskSupport
{
    /// <summary>Gets the day after today as the API sees it: a day on which every slot without weekdays is open.</summary>
    /// <returns>The day.</returns>
    public static DateOnly Tomorrow() => AdventureParksTestSupport.Today().AddDays(1);

    /// <summary>Gets the ISO weekday (1 = Monday ... 7 = Sunday) of a day.</summary>
    /// <param name="day">The day.</param>
    /// <returns>The weekday.</returns>
    public static int IsoWeekday(this DateOnly day) => day.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)day.DayOfWeek;

    /// <summary>Creates a slot and returns it.</summary>
    /// <param name="client">The client of a manager.</param>
    /// <param name="start">The start time.</param>
    /// <param name="end">The end time.</param>
    /// <param name="extra">Fields to add.</param>
    /// <returns>The created slot.</returns>
    public static Task<JsonElement> CreateSlotAsync(this HttpClient client, string start, string end, params (string Key, object? Value)[] extra)
    {
        ArgumentNullException.ThrowIfNull(client);
        var body = new Dictionary<string, object?>(StringComparer.Ordinal) { ["start_time"] = start, ["end_time"] = end };
        foreach (var (key, value) in extra)
        {
            body[key] = value;
        }

        return client.CreateAsync(AdventureParksTestSupport.Root + "/slots", body);
    }

    /// <summary>Registers harnesses of a size and returns the items.</summary>
    /// <param name="client">The client of a manager.</param>
    /// <param name="size">The size.</param>
    /// <param name="count">How many.</param>
    /// <param name="prefix">The serial code prefix.</param>
    /// <returns>The items created.</returns>
    public static Task<JsonElement> StockHarnessesAsync(this HttpClient client, string size, int count, string prefix)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.CreateAsync(
            AdventureParksTestSupport.Root + "/ppe/batch",
            new { category = "HARNESS", size, prefix, count, manufacturer_max_lifespan_date = "2099-12-31" });
    }

    /// <summary>Builds the body of a booking.</summary>
    /// <param name="slotId">The slot.</param>
    /// <param name="day">The day.</param>
    /// <param name="lines">The harnesses wanted per size.</param>
    /// <returns>The body.</returns>
    public static object BookingBody(string slotId, DateOnly day, params (string Size, int Quantity)[] lines) =>
        new
        {
            slot_id = slotId,
            slot_date = day.Iso(),
            contact_name = "Mario Rossi",
            contact_email = "mario@example.test",
            contact_phone = "+41 79 000 00 00",
            lines = lines.Select(l => new { size = l.Size, quantity = l.Quantity }).ToArray(),
        };

    /// <summary>Books a slot and returns the ticket.</summary>
    /// <param name="client">The client.</param>
    /// <param name="slotId">The slot.</param>
    /// <param name="day">The day.</param>
    /// <param name="lines">The harnesses wanted per size.</param>
    /// <returns>The ticket.</returns>
    public static Task<JsonElement> BookAsync(this HttpClient client, string slotId, DateOnly day, params (string Size, int Quantity)[] lines)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.CreateAsync(AdventureParksTestSupport.Root + "/tickets", BookingBody(slotId, day, lines));
    }

    /// <summary>Posts a desk action of a ticket.</summary>
    /// <param name="client">The client.</param>
    /// <param name="ticketId">The ticket.</param>
    /// <param name="action">The action segment, such as "start-course".</param>
    /// <param name="body">The body, or an empty object.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> DeskAsync(this HttpClient client, string ticketId, string action, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{AdventureParksTestSupport.Root}/tickets/{ticketId}/{action}", body ?? new { });
    }

    /// <summary>
    /// Registers the visitors of a ticket. A waiver that is signed goes through the public waiver route, the way a visitor
    /// registers; the visitors and the waiver are added straight to the store only when the group cannot sign (an unsigned
    /// ticket, or visitors that do not match the headcount of the ticket).
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="world">The park.</param>
    /// <param name="ticketId">The ticket.</param>
    /// <param name="sizes">The size of each visitor; the first one signs.</param>
    /// <param name="signWaiver">Whether the waiver is signed and the ticket moves to WAIVER_SIGNED.</param>
    /// <returns>The identifiers of the visitors, the signer first.</returns>
    public static Task<string[]> SeedVisitorsAsync(this ApiFactory factory, AdventureParksWorld world, string ticketId, string[] sizes, bool signWaiver = true)
    {
        ArgumentNullException.ThrowIfNull(factory);
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(sizes);
        return RegisterAsync(factory, world, Guid.Parse(ticketId), sizes, signWaiver);
    }

    private static async Task<string[]> RegisterAsync(ApiFactory factory, AdventureParksWorld world, Guid id, string[] sizes, bool signWaiver)
    {
        if (signWaiver && sizes.Length > 0)
        {
            var (token, headcount) = await factory.InGlobalScopeAsync(async db =>
            {
                var ticket = await db.Set<Ticket>().IgnoreQueryFilters().SingleAsync(t => t.Id == id);
                return (ticket.PublicToken, ticket.Headcount);
            });
            if (headcount == sizes.Length)
            {
                return await SignAsync(factory, token, sizes);
            }
        }

        return await AddDirectlyAsync(factory, world, id, sizes, signWaiver);
    }

    private static (int Height, int Weight) Measures(string size) => size switch
    {
        PpeSizes.Baby => (95, 15),
        PpeSizes.Junior => (125, 28),
        PpeSizes.Xl => (200, 120),
        _ => (178, 75),
    };

    private static async Task<string[]> SignAsync(ApiFactory factory, string token, string[] sizes)
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var (signerHeight, signerWeight) = Measures(sizes[0]);
        var body = new
        {
            signer = new { full_name = "Visitor 1", fiscal_code = "RSSMRA80A01H501U", phone = "+41790000000", email = "visitor@example.test", birth_date = "1980-01-01", height_cm = signerHeight, weight_kg = signerWeight },
            minors = sizes.Skip(1).Select((size, index) => new
            {
                full_name = string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Visitor {index + 2}"),
                birth_date = "2010-05-05",
                height_cm = Measures(size).Height,
                weight_kg = Measures(size).Weight,
            }).ToArray(),
            signature_data = "data:image/png;base64,iVBORw0KGgo=",
            accepted_rules = true,
        };
        using var response = await anonymous.PostAsJsonAsync($"{AdventureParksTestSupport.Root}/public/waiver/{token}/sign", body);
        response.EnsureSuccessStatusCode();
        var people = (await response.ReadJsonAsync()).GetProperty("data").GetProperty("participants");
        return [.. people.EnumerateArray().OrderBy(p => p.GetProperty("full_name").GetString(), StringComparer.Ordinal).Select(p => p.Id())];
    }

    private static Task<string[]> AddDirectlyAsync(ApiFactory factory, AdventureParksWorld world, Guid id, string[] sizes, bool signWaiver) =>
        factory.InGlobalScopeAsync(async db =>
        {
            var ids = new List<string>();
            for (var i = 0; i < sizes.Length; i++)
            {
                var visitor = new TicketParticipant(id, string.Create(System.Globalization.CultureInfo.InvariantCulture, $"Visitor {i + 1}")) { IsSigner = i == 0, Size = sizes[i], HeightCm = 175.5m };
                visitor.AssignTenant(world.Tenant);
                _ = db.Add(visitor);
                ids.Add(visitor.Id.ToString());
            }

            if (signWaiver)
            {
                var waiver = new SafetyWaiver(id, "Visitor 1", "data:image/png;base64,AA", AdventureParksDefaults.WaiverVersionId, DateTime.UtcNow) { AcceptedRules = true };
                waiver.AssignTenant(world.Tenant);
                _ = db.Add(waiver);
                var ticket = await db.Set<Ticket>().IgnoreQueryFilters().SingleAsync(t => t.Id == id);
                ticket.TransitionTo(TicketStatuses.WaiverSigned);
            }

            _ = await db.SaveChangesAsync();
            return ids.ToArray();
        });
}
