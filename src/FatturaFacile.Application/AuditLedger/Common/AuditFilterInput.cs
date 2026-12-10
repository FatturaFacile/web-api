// <copyright file="AuditFilterInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.AuditLedger;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// The filters of a search or of an export of the audit ledger, as the client sent them (validated by <see cref="AuditFilterValidator{T}"/>).
/// </summary>
/// <param name="From">The first day (yyyy-MM-dd).</param>
/// <param name="To">The last day (yyyy-MM-dd).</param>
/// <param name="Actor">The actor reference, user id or impersonator.</param>
/// <param name="Action">The action.</param>
/// <param name="ResourceType">The resource type.</param>
/// <param name="CompanyId">The company.</param>
/// <param name="Channel">The channel ("web", "desktop", "mobile", "api").</param>
/// <param name="Category">The category.</param>
/// <param name="Ip">The client address.</param>
public sealed record AuditFilterInput(
    string? From = null,
    string? To = null,
    string? Actor = null,
    string? Action = null,
    string? ResourceType = null,
    string? CompanyId = null,
    string? Channel = null,
    string? Category = null,
    string? Ip = null)
{
    /// <summary>
    /// The format of the days.
    /// </summary>
    public const string DayFormat = "yyyy-MM-dd";

    /// <summary>
    /// The channels a client can be filtered by.
    /// </summary>
    public static readonly IReadOnlyList<string> Channels = ["web", "desktop", "mobile", "api"];

    /// <summary>
    /// Parses a day.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="day">The day.</param>
    /// <returns><see langword="true"/> when the text is a day in the "yyyy-MM-dd" format.</returns>
    public static bool TryParseDay(string? text, out DateOnly day) =>
        DateOnly.TryParseExact(text, DayFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out day);

    /// <summary>
    /// Gets the filters that are not the window, as stored with an export (only the ones that are present).
    /// </summary>
    /// <returns>The filters by name.</returns>
    public IReadOnlyDictionary<string, string> Present()
    {
        var filters = new Dictionary<string, string>(StringComparer.Ordinal);
        Add(filters, "actor", Actor);
        Add(filters, "action", Action);
        Add(filters, "resource_type", ResourceType);
        Add(filters, "company_id", CompanyId);
        Add(filters, "channel", Channel);
        Add(filters, "category", Category);
        Add(filters, "ip", Ip);
        return filters;
    }

    /// <summary>
    /// Narrows a query of the ledger by these filters.
    /// </summary>
    /// <param name="query">The query.</param>
    /// <returns>The filtered query.</returns>
    public IQueryable<AuditLedgerEntry> ApplyTo(IQueryable<AuditLedgerEntry> query)
    {
        ArgumentNullException.ThrowIfNull(query);
        if (TryParseDay(From, out var from))
        {
            var start = from.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(e => e.EventTimestamp >= start);
        }

        if (TryParseDay(To, out var to))
        {
            var end = to.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
            query = query.Where(e => e.EventTimestamp < end);
        }

        if (!string.IsNullOrWhiteSpace(Actor))
        {
            var actor = Actor.Trim();
            var actorId = Guid.TryParse(actor, out var parsed) ? parsed : (Guid?)null;
            query = query.Where(e => e.ActorRef == actor || e.ImpersonatorRef == actor || (actorId != null && e.ActorUserId == actorId));
        }

        if (!string.IsNullOrWhiteSpace(Action))
        {
            var action = Action.Trim().ToUpperInvariant();
            query = query.Where(e => e.Action == action);
        }

        if (!string.IsNullOrWhiteSpace(ResourceType))
        {
            var types = AuditResourceTypes.Candidates(ResourceType);
            query = query.Where(e => types.Contains(e.ResourceType));
        }

        if (Guid.TryParse(CompanyId, out var company))
        {
            query = query.Where(e => e.CompanyId == company);
        }

        if (!string.IsNullOrWhiteSpace(Channel))
        {
            var channel = Channel.Trim();
            query = query.Where(e => e.Channel == channel);
        }

        if (!string.IsNullOrWhiteSpace(Category))
        {
            var category = Category.Trim();
            query = query.Where(e => e.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(Ip))
        {
            var ip = AuditIp.Truncate(Ip) ?? Ip.Trim();
            query = query.Where(e => e.IpAddress == ip);
        }

        return query;
    }

    private static void Add(Dictionary<string, string> filters, string name, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
        {
            filters[name] = value.Trim();
        }
    }
}
