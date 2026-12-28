// <copyright file="PlatformStreamResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PlatformScalability;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace FatturaFacile.Api.PlatformScalability;

/// <summary>Writes a dataset into the response while it is read.</summary>
/// <param name="stream">The stream.</param>
public sealed class PlatformStreamResult(DataStreamDto stream) : IActionResult
{
    /// <inheritdoc/>
    public Task ExecuteResultAsync(ActionContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        var response = context.HttpContext.Response;
        response.ContentType = stream.ContentType;
        var disposition = new ContentDispositionHeaderValue("attachment");
        disposition.SetHttpFileName(stream.FileName);
        response.Headers.ContentDisposition = disposition.ToString();
        response.Headers.CacheControl = "no-store";
        response.Headers["X-Accel-Buffering"] = "no";
        return stream.WriteAsync(response.Body, context.HttpContext.RequestAborted);
    }
}
