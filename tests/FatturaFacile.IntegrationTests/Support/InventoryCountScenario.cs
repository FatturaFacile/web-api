// <copyright file="InventoryCountScenario.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Shortcuts for the count workflow tests: open a count of the seeded stock and record what the counter found.
/// </summary>
public static class InventoryCountScenario
{
    /// <summary>
    /// The path of the counts.
    /// </summary>
    public const string Root = InventoryTestSupport.Root + "/counts";

    /// <summary>
    /// Gets today in the format of the API.
    /// </summary>
    public static string Today => DateTime.UtcNow.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    /// <summary>
    /// Opens a count of the seeded warehouse: one line holding 500 units of the first item.
    /// </summary>
    /// <param name="client">An authenticated manager.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="freezes">Whether the count freezes the stock.</param>
    /// <returns>The session and its only line.</returns>
    public static Task<(string Id, string LineId)> OpenAsync(HttpClient client, Guid warehouse, bool freezes = false)
    {
        ArgumentNullException.ThrowIfNull(client);
        return OpenCoreAsync(client, warehouse, freezes);
    }

    /// <summary>
    /// Records the quantity found on a line.
    /// </summary>
    /// <param name="client">An authenticated counter.</param>
    /// <param name="session">The session.</param>
    /// <param name="line">The line.</param>
    /// <param name="quantity">The quantity found.</param>
    /// <param name="clientEntryId">The id the client gave to the entry.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> RecordAsync(HttpClient client, string session, string line, decimal quantity, Guid? clientEntryId = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{Root}/{session}/record-count", new { session_line_id = line, counted_quantity = quantity, client_entry_id = clientEntryId });
    }

    /// <summary>
    /// Records the quantity found on a line and discards the answer.
    /// </summary>
    /// <param name="client">An authenticated counter.</param>
    /// <param name="session">The session.</param>
    /// <param name="line">The line.</param>
    /// <param name="quantity">The quantity found.</param>
    /// <returns>A task that completes when the count is recorded.</returns>
    public static async Task CountAsync(HttpClient client, string session, string line, decimal quantity)
    {
        using var response = await RecordAsync(client, session, line, quantity);
        _ = response.EnsureSuccessStatusCode();
    }

    /// <summary>
    /// Reads the status of a count.
    /// </summary>
    /// <param name="client">An authenticated user.</param>
    /// <param name="session">The session.</param>
    /// <returns>The status.</returns>
    public static Task<string> StatusAsync(HttpClient client, string session)
    {
        ArgumentNullException.ThrowIfNull(client);
        return StatusCoreAsync(client, session);
    }

    /// <summary>
    /// Reads the names of the events of a count.
    /// </summary>
    /// <param name="client">An owner or admin.</param>
    /// <param name="session">The session.</param>
    /// <returns>The event names, oldest first.</returns>
    public static Task<IReadOnlyList<string>> EventsAsync(HttpClient client, string session)
    {
        ArgumentNullException.ThrowIfNull(client);
        return EventsCoreAsync(client, session);
    }

    /// <summary>
    /// Tells whether a JSON object has a property.
    /// </summary>
    /// <param name="element">The object.</param>
    /// <param name="name">The property.</param>
    /// <returns><see langword="true"/> when it is there.</returns>
    public static bool HasProperty(this JsonElement element, string name) => element.TryGetProperty(name, out _);

    private static async Task<(string Id, string LineId)> OpenCoreAsync(HttpClient client, Guid warehouse, bool freezes)
    {
        using var created = await client.PostAsJsonAsync(Root, new { warehouse_id = warehouse, scheduled_date = Today, count_type = "full_physical", freezes_stock = freezes });
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        return (data.Id(), data.GetProperty("lines")[0].Id());
    }

    private static async Task<string> StatusCoreAsync(HttpClient client, string session)
    {
        using var shown = await client.GetAtAsync($"{Root}/{session}");
        return (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString()!;
    }

    private static async Task<IReadOnlyList<string>> EventsCoreAsync(HttpClient client, string session)
    {
        using var shown = await client.GetAtAsync($"{Root}/{session}/events");
        var data = (await shown.ReadJsonAsync()).GetProperty("data");
        return [.. data.EnumerateArray().Select(e => e.GetProperty("event").GetString()!)];
    }
}
