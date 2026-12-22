// <copyright file="StorePortalTicketForm.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Portal;

/// <summary>
/// Multipart form model for POST /api/v1/portal/tickets.
/// </summary>
public sealed class StorePortalTicketForm
{
    /// <summary>Gets or sets the support request kind.</summary>
    [FromForm(Name = "kind")]
    public string? Kind { get; set; }

    /// <summary>Gets or sets the ticket subject.</summary>
    [FromForm(Name = "subject")]
    public string? Subject { get; set; }

    /// <summary>Gets or sets the ticket description.</summary>
    [FromForm(Name = "description")]
    public string? Description { get; set; }

    /// <summary>Gets or sets the optional linked invoice identifier.</summary>
    [FromForm(Name = "invoice_id")]
    public Guid? InvoiceId { get; set; }

    /// <summary>Gets or sets the optional linked sales order identifier.</summary>
    [FromForm(Name = "order_id")]
    public Guid? OrderId { get; set; }

    /// <summary>Gets or sets the optional linked delivery note identifier.</summary>
    [FromForm(Name = "ddt_id")]
    public Guid? DdtId { get; set; }

    /// <summary>Gets or sets the uploaded attachments.</summary>
    [FromForm(Name = "attachments")]
    public IReadOnlyList<IFormFile>? Attachments { get; set; }
}
