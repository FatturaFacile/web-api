// <copyright file="HumanResourcesAnalyticsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.HumanResources.Analytics;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The workforce analytics: headcount, turnover, length of service, absenteeism, positions and upcoming expiries. They read the
/// human resources data of the active tenant and need access to the human resources module. All of them read the same query string:
/// "from", "to" and "as_of" (yyyy-MM-dd), "granularity" (month, quarter, year) and "days" (1 to 365); each analysis uses what it needs.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr/analytics")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesAnalyticsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";

    /// <summary>Counts the people employed on "as_of" by department, contract type and employment type, with the headcount at the end of each month.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("headcount", Name = "hr.analytics.headcount")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<HeadcountAnalyticsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Headcount(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetHeadcountAnalyticsQuery(Filter()), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.analytics_headcount", "Headcount", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Measures the turnover of the range by period, with the exit interviews by reason.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("turnover", Name = "hr.analytics.turnover")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TurnoverAnalyticsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Turnover(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTurnoverAnalyticsQuery(Filter()), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.analytics_turnover", "Turnover", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Measures the length of service of the people employed on "as_of".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("tenure", Name = "hr.analytics.tenure")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TenureAnalyticsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Tenure(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTenureAnalyticsQuery(Filter()), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.analytics_tenure", "Tenure", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Measures the absenteeism of the range from the approved leave requests; vacation, rol and study leave are planned and not counted as absence.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("absenteeism", Name = "hr.analytics.absenteeism")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AbsenteeismAnalyticsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Absenteeism(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAbsenteeismAnalyticsQuery(Filter()), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.analytics_absenteeism", "Absenteeism", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Compares the budgeted headcount of the active positions with the people employed on "as_of".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("positions", Name = "hr.analytics.positions")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PositionsAnalyticsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Positions(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPositionsAnalyticsQuery(Filter()), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.analytics_positions", "Positions", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the probation periods and the active contracts that end within "days" (90 by default) from today.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("upcoming-expiries", Name = "hr.analytics.upcoming-expiries")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<UpcomingExpiriesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpcomingExpiries(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetUpcomingExpiriesAnalyticsQuery(Filter()), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.analytics_upcoming_expiries", "Upcoming expiries", cancellationToken).ConfigureAwait(false);
    }

    private HrAnalyticsFilter Filter()
    {
        var query = new QueryReader(Request.Query);
        return new HrAnalyticsFilter(query.ReadDate("from"), query.ReadDate("to"), query.ReadDate("as_of"), query.ReadText("granularity"), query.ReadInt("days"));
    }

    private async Task<IActionResult> SucceededAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
