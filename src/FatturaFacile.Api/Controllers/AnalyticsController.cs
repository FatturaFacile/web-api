// <copyright file="AnalyticsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Analytics;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Analytics;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Due calendar, revenue comparison and breakdowns (module "analytics").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(AnalyticsRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AnalyticsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Open items by due date; "from", "to", "direction", "contact_id" and "overdue_only" filter them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("due-calendar", Name = "analytics.due-calendar")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<DueCalendarDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DueCalendar(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new DueCalendarQuery(
            query.ReadText("from"),
            query.ReadText("to"),
            query.ReadText("direction"),
            query.ReadGuid("contact_id"),
            query.ReadText("overdue_only"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("dueCalendar", "Due calendar retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Monthly net revenue of "year" against the year before.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("revenue-comparison", Name = "analytics.revenue-comparison")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<RevenueComparisonDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RevenueComparison(CancellationToken cancellationToken)
    {
        var request = new RevenueComparisonQuery(new QueryReader(Request.Query).ReadText("year"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("revenueComparison", "Revenue comparison retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>A year against the year before by "customer-type", "product" or "purchases".</summary>
    /// <param name="dimension">The dimension.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("breakdown/{dimension}", Name = "analytics.breakdown")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<BreakdownDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Breakdown(string dimension, CancellationToken cancellationToken)
    {
        var request = new BreakdownQuery(dimension, new QueryReader(Request.Query).ReadText("year"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("breakdown", "Breakdown retrieved", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(AnalyticsRoutes.Messages + key, fallback, cancellationToken);
}
