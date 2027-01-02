// <copyright file="SelfBillingHttp.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.SupplierPortals;

/// <summary>Downloads of self-billing files: attachments that no cache keeps and no browser reinterprets.</summary>
public static class SelfBillingHttp
{
    /// <summary>The file as an attachment.</summary>
    /// <param name="controller">The controller.</param>
    /// <param name="file">The file.</param>
    /// <returns>The response.</returns>
    public static FileContentResult Attachment(ControllerBase controller, RfqFile file)
    {
        ArgumentNullException.ThrowIfNull(controller);
        ArgumentNullException.ThrowIfNull(file);
        controller.Response.Headers.XContentTypeOptions = "nosniff";
        controller.Response.Headers.CacheControl = "private, no-store";
        return controller.File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
