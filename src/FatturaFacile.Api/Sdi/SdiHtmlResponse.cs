// <copyright file="SdiHtmlResponse.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Api.Middleware;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Sdi;

/// <summary>
/// An HTML rendering of a third party document: sandboxed, without scripts or external resources.
/// </summary>
public static class SdiHtmlResponse
{
    /// <summary>The content security policy of the rendering.</summary>
    public const string ContentSecurityPolicy = "default-src 'none'; style-src 'unsafe-inline'; sandbox";

    /// <summary>
    /// Builds the result and sets its policy.
    /// </summary>
    /// <param name="context">The HTTP context.</param>
    /// <param name="html">The rendering.</param>
    /// <returns>The result.</returns>
    public static ContentResult Create(HttpContext context, string html)
    {
        ArgumentNullException.ThrowIfNull(context);
        context.Items[SecurityHeadersMiddleware.ContentSecurityPolicyItem] = ContentSecurityPolicy;
        return new ContentResult { Content = html, ContentType = "text/html; charset=UTF-8", StatusCode = StatusCodes.Status200OK };
    }
}
