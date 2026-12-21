// <copyright file="PortalHttpRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Portal;

namespace FatturaFacile.Api.Portal;

/// <summary>
/// Helpers for reading portal session bearer tokens, client metadata, and portal slug headers from HTTP requests.
/// </summary>
internal static class PortalHttpRequest
{
    /// <summary>Extracts the Bearer token from the Authorization header, if present.</summary>
    /// <param name="request">The HTTP request.</param>
    /// <returns>The bearer token, or <see langword="null"/>.</returns>
    public static string? BearerToken(HttpRequest request)
    {
        var header = request.Headers.Authorization.ToString();
        if (string.IsNullOrWhiteSpace(header))
        {
            return null;
        }

        const string Prefix = "Bearer ";
        return header.StartsWith(Prefix, StringComparison.OrdinalIgnoreCase)
            ? header[Prefix.Length..].Trim()
            : null;
    }

    /// <summary>Extracts the client IP address string.</summary>
    /// <param name="context">The HTTP context.</param>
    /// <returns>The IP address string.</returns>
    public static string IpAddress(HttpContext context) =>
        context.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

    /// <summary>Extracts the User-Agent header value, if present.</summary>
    /// <param name="request">The HTTP request.</param>
    /// <returns>The user agent string, or <see langword="null"/>.</returns>
    public static string? UserAgent(HttpRequest request) =>
        request.Headers.UserAgent.ToString() is { Length: > 0 } ua ? ua : null;

    /// <summary>Extracts the portal slug from query parameter "slug" or header "X-Portal-Slug".</summary>
    /// <param name="request">The HTTP request.</param>
    /// <returns>The slug, or <see langword="null"/>.</returns>
    public static string? Slug(HttpRequest request) =>
        request.Query.TryGetValue("slug", out var querySlug) && !string.IsNullOrWhiteSpace(querySlug)
            ? querySlug.ToString()
            : ReadHeaderSlug(request);

    /// <summary>Reads uploaded files from form file bindings into application attachment inputs.</summary>
    /// <param name="files">The uploaded form files.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list of attachment inputs.</returns>
    public static async Task<IReadOnlyList<PortalTicketAttachmentInput>> ReadAttachmentsAsync(
        IReadOnlyList<IFormFile>? files,
        CancellationToken cancellationToken)
    {
        if (files is null || files.Count == 0)
        {
            return [];
        }

        List<PortalTicketAttachmentInput> results = [];
        foreach (var file in files)
        {
            await using var stream = new MemoryStream();
            await file.CopyToAsync(stream, cancellationToken).ConfigureAwait(false);
            results.Add(new PortalTicketAttachmentInput(
                file.FileName,
                string.IsNullOrWhiteSpace(file.ContentType) ? "application/octet-stream" : file.ContentType,
                stream.ToArray()));
        }

        return results;
    }

    private static string? ReadHeaderSlug(HttpRequest request) =>
        request.Headers.TryGetValue("X-Portal-Slug", out var headerSlug) && !string.IsNullOrWhiteSpace(headerSlug)
            ? headerSlug.ToString()
            : null;
}
