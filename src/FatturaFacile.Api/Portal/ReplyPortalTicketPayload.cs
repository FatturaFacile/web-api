// <copyright file="ReplyPortalTicketPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Api.Portal;

/// <summary>
/// Request body for POST /api/v1/portal/tickets/{token}/reply/{ticketId} when submitted as JSON.
/// </summary>
/// <param name="Message">The reply message body.</param>
/// <param name="AuthorName">Optional author display name.</param>
public sealed record ReplyPortalTicketPayload(
    string? Message,
    [property: JsonPropertyName("author_name")] string? AuthorName = null);
