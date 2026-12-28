// <copyright file="ReportingFeedController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Application.DataExport;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The read-only feed for reporting tools, authenticated with an API key of scope "reporting.read".</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/reporting")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.ReportDownloadPolicy)]
public sealed class ReportingFeedController(ISender mediator) : ControllerBase
{
    private const string Bearer = "Bearer ";

    /// <summary>A page of a dataset.</summary>
    /// <param name="dataset">invoices, purchases, payments or contacts.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="top">The page size, at most 1000.</param>
    /// <param name="skip">The rows to skip.</param>
    /// <param name="authorization">The "Bearer" API key.</param>
    /// <param name="apiKey">The API key, when not sent as bearer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet("feed/{dataset:regex(^(invoices|purchases|payments|contacts)$)}", Name = "reporting.feed")]
    [ProducesResponseType<ReportingFeedDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The bound query and headers of the feed.")]
    public async Task<IActionResult> Feed(
        string dataset,
        [FromQuery] string? from,
        [FromQuery] string? to,
        [FromQuery(Name = "$top")] int? top,
        [FromQuery(Name = "$skip")] int? skip,
        [FromHeader(Name = "Authorization")] string? authorization,
        [FromHeader(Name = "X-Api-Key")] string? apiKey,
        CancellationToken cancellationToken)
    {
        var token = authorization?.StartsWith(Bearer, StringComparison.OrdinalIgnoreCase) == true
            ? authorization[Bearer.Length..].Trim()
            : apiKey;
        var size = Math.Clamp(top ?? 100, 1, 1000);
        var offset = Math.Max(0, skip ?? 0);
        var page = await mediator.Send(new ReadReportingFeedCommand(token, dataset, from, to, size, offset), cancellationToken).ConfigureAwait(false);
        if (page is null)
        {
            return Problem(detail: "The API key is missing, revoked or expired.", statusCode: StatusCodes.Status401Unauthorized, title: "Invalid API Key");
        }

        Response.Headers.CacheControl = "private, no-store";
        return Ok((long)offset + size < page.Count ? page with { NextLink = NextLink(size, offset + size) } : page);
    }

    private string NextLink(int top, int skip)
    {
        var query = Request.Query
            .Where(p => p.Key is not ("$top" or "$skip"))
            .Select(p => Uri.EscapeDataString(p.Key) + "=" + Uri.EscapeDataString(p.Value.ToString()))
            .Append(string.Create(CultureInfo.InvariantCulture, $"$top={top}"))
            .Append(string.Create(CultureInfo.InvariantCulture, $"$skip={skip}"));
        return $"{Request.Scheme}://{Request.Host}{Request.PathBase}{Request.Path}?{string.Join('&', query)}";
    }
}
