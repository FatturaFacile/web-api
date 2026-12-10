// <copyright file="AuditExportRequestBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The body of a request to export the audit ledger (properties are snake_case on the wire).
/// </summary>
public sealed class AuditExportRequestBody
{
    /// <summary>
    /// Gets or sets the first day (yyyy-MM-dd).
    /// </summary>
    public string? From { get; set; }

    /// <summary>
    /// Gets or sets the last day (yyyy-MM-dd).
    /// </summary>
    public string? To { get; set; }

    /// <summary>
    /// Gets or sets the actor filter.
    /// </summary>
    public string? Actor { get; set; }

    /// <summary>
    /// Gets or sets the action filter.
    /// </summary>
    public string? Action { get; set; }

    /// <summary>
    /// Gets or sets the resource type filter.
    /// </summary>
    public string? ResourceType { get; set; }

    /// <summary>
    /// Gets or sets the company filter.
    /// </summary>
    public string? CompanyId { get; set; }

    /// <summary>
    /// Gets or sets the channel filter.
    /// </summary>
    public string? Channel { get; set; }

    /// <summary>
    /// Gets or sets the category filter.
    /// </summary>
    public string? Category { get; set; }

    /// <summary>
    /// Gets or sets the client address filter.
    /// </summary>
    public string? Ip { get; set; }

    /// <summary>
    /// Gets or sets the idempotency key, used when no "Idempotency-Key" header is sent.
    /// </summary>
    public string? IdempotencyKey { get; set; }
}
