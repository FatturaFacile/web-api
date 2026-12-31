// <copyright file="RequisitionHttp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Api.Buying;

/// <summary>
/// The request parsing shared by the two requisition controllers.
/// </summary>
public static class RequisitionHttp
{
    /// <summary>
    /// Builds the listing query from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <param name="pendingForCaller">Whether only the requisitions awaiting the caller are wanted.</param>
    /// <returns>The query.</returns>
    public static ListRequisitionsQuery ReadList(IQueryCollection query, bool pendingForCaller)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListRequisitionsQuery(
            GridRequestReader.Read(query),
            Text(query, "status"),
            Text(query, "urgency"),
            QueryGuids.Read(Text(query, "cost_center_id")),
            QueryGuids.Read(Text(query, "project_id")),
            QueryGuids.Read(Text(query, "requester_id") ?? Text(query, "requested_by")),
            Date(Text(query, "date_from")),
            Date(Text(query, "date_to")),
            Text(query, "search"),
            pendingForCaller,
            Text(query, "sort"));
    }

    /// <summary>
    /// Reads the optional JSON body of an action, never failing on an empty or non-object body.
    /// </summary>
    /// <param name="body">The body, when sent.</param>
    /// <param name="name">The string field.</param>
    /// <returns>The string, or <see langword="null"/>.</returns>
    public static string? ReadString(JsonElement? body, string name) =>
        body is { ValueKind: JsonValueKind.Object } json && json.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;

    /// <summary>
    /// Reads a boolean field of the optional JSON body.
    /// </summary>
    /// <param name="body">The body, when sent.</param>
    /// <param name="name">The field.</param>
    /// <returns>The flag, <see langword="false"/> when absent.</returns>
    public static bool Flag(JsonElement? body, string name) =>
        body is { ValueKind: JsonValueKind.Object } json && json.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.True;

    /// <summary>
    /// Gets the caller address.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>The address, or <see langword="null"/>.</returns>
    public static string? Address(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return context.Connection.RemoteIpAddress?.ToString();
    }

    /// <summary>
    /// Gets the caller user agent.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>The user agent, or <see langword="null"/>.</returns>
    public static string? Agent(HttpContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var agent = context.Request.Headers.UserAgent.ToString();
        return agent.Length > 0 ? agent : null;
    }

    /// <summary>
    /// Builds the listing envelope.
    /// </summary>
    /// <typeparam name="T">The row type.</typeparam>
    /// <param name="result">The grid result.</param>
    /// <param name="message">The message.</param>
    /// <returns>The envelope.</returns>
    public static object Envelope<T>(Application.Grid.GridResult<T> result, string message)
    {
        ArgumentNullException.ThrowIfNull(result);
        return result.IsValues ? ApiResponse.Values(result.Values!) : ApiResponse.Paged(result.Page!, message);
    }

    private static string? Text(IQueryCollection query, string name) =>
        query.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;

    private static DateOnly? Date(string? value) =>
        DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;
}
