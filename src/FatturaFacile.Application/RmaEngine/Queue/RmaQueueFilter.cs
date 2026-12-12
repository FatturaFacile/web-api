// <copyright file="RmaQueueFilter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.RmaEngine.Queue;

/// <summary>
/// The filters of the queue of returns and of its KPI strip (Laravel "GetRmaInspectionQueueQuery"): the status (a comma separated
/// list), the queue stage, the channel, the carrier, the minimum age in days, the legal entity, the fiscal country, the customer, a
/// search term over the number, the tracking number and the customer name, and the period of the request.
/// </summary>
/// <param name="Status">The statuses, separated by commas.</param>
/// <param name="Stage">The queue stage: "pending_approval", "in_transit", "awaiting_inspection" or "ready_for_settlement".</param>
/// <param name="Channel">The channel the request came from.</param>
/// <param name="CarrierCode">The carrier of the waybill.</param>
/// <param name="AgingDays">The minimum age of a return that is not final, in days.</param>
/// <param name="LegalEntityId">The legal entity.</param>
/// <param name="FiscalCountry">The fiscal regime.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="Search">The search term.</param>
/// <param name="From">The first day of the request, "yyyy-MM-dd".</param>
/// <param name="To">The last day of the request, "yyyy-MM-dd".</param>
/// <param name="OldestFirst">Whether the oldest requests come first ("sort=aging").</param>
public sealed record RmaQueueFilter(
    string? Status,
    string? Stage,
    string? Channel,
    string? CarrierCode,
    string? AgingDays,
    string? LegalEntityId,
    string? FiscalCountry,
    string? CustomerId,
    string? Search,
    string? From,
    string? To,
    bool OldestFirst)
{
    /// <summary>
    /// Reads a day written as "yyyy-MM-dd".
    /// </summary>
    /// <param name="value">The text.</param>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when the text is a day.</returns>
    public static bool TryDay(string? value, out DateOnly day) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out day);

    /// <summary>
    /// Gets the same filters without the status and the stage, which the KPI strip sets itself.
    /// </summary>
    /// <returns>The filters of the strip.</returns>
    public RmaQueueFilter WithoutStatus() => this with { Status = null, Stage = null };
}
