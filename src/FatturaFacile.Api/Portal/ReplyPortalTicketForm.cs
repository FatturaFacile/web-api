// <copyright file="ReplyPortalTicketForm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Portal;

/// <summary>
/// Multipart form model for POST /api/v1/portal/tickets/{token}/reply/{ticketId}.
/// </summary>
public sealed class ReplyPortalTicketForm
{
    /// <summary>Gets or sets the reply message body.</summary>
    [FromForm(Name = "message")]
    public string? Message { get; set; }

    /// <summary>Gets or sets the optional author display name.</summary>
    [FromForm(Name = "author_name")]
    public string? AuthorName { get; set; }

    /// <summary>Gets or sets the uploaded attachments.</summary>
    [FromForm(Name = "attachments")]
    public IReadOnlyList<IFormFile>? Attachments { get; set; }
}
