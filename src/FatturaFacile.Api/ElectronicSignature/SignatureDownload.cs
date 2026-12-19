// <copyright file="SignatureDownload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ElectronicSignature;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace FatturaFacile.Api.ElectronicSignature;

/// <summary>Serves the documents of the envelopes: shown in the browser, never sniffed, never cached.</summary>
public static class SignatureDownload
{
    /// <summary>Serves a file inline.</summary>
    /// <param name="controller">The controller.</param>
    /// <param name="file">The file.</param>
    /// <returns>The result.</returns>
    public static FileContentResult Inline(ControllerBase controller, SignatureFile file)
    {
        ArgumentNullException.ThrowIfNull(controller);
        ArgumentNullException.ThrowIfNull(file);
        var headers = controller.Response.Headers;
        headers.ContentDisposition = new ContentDispositionHeaderValue("inline") { FileName = file.FileName }.ToString();
        headers.XContentTypeOptions = "nosniff";
        headers.CacheControl = "private, no-store";
        return controller.File(file.Content.ToArray(), file.ContentType);
    }
}
