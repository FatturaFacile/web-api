// <copyright file="SecurityAuditRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Audit;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Security;

/// <summary>
/// The query string of "GET settings/security/audit".
/// </summary>
public sealed class SecurityAuditRequest
{
    /// <summary>
    /// Gets or sets the first instant (UTC).
    /// </summary>
    [FromQuery(Name = "from")]
    public DateTime? From { get; set; }

    /// <summary>
    /// Gets or sets the last instant (UTC).
    /// </summary>
    [FromQuery(Name = "to")]
    public DateTime? To { get; set; }

    /// <summary>
    /// Gets or sets the user the event is about.
    /// </summary>
    [FromQuery(Name = "user_id")]
    public Guid? UserId { get; set; }

    /// <summary>
    /// Gets or sets the event types, comma separated.
    /// </summary>
    [FromQuery(Name = "event_type")]
    public string? EventType { get; set; }

    /// <summary>
    /// Gets or sets the outcome, "success" or "failure".
    /// </summary>
    [FromQuery(Name = "status")]
    public string? Status { get; set; }

    /// <summary>
    /// Gets or sets the authentication method.
    /// </summary>
    [FromQuery(Name = "auth_method")]
    public string? AuthMethod { get; set; }

    /// <summary>
    /// Gets or sets the page, from 1.
    /// </summary>
    [FromQuery(Name = "page")]
    public int Page { get; set; } = 1;

    /// <summary>
    /// Gets or sets the page size, 5 to 100.
    /// </summary>
    [FromQuery(Name = "per_page")]
    public int PerPage { get; set; } = 25;

    /// <summary>
    /// Converts the request to the query.
    /// </summary>
    /// <returns>The query.</returns>
    public ListSecurityAuditQuery ToQuery() => new(From, To, UserId, EventType, Status, AuthMethod, Page, PerPage);
}
