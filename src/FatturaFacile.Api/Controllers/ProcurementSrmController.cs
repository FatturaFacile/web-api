// <copyright file="ProcurementSrmController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Procurement.Srm;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The supplier relationship management views of the procurement module (Laravel "SrmController"): the dashboard and the
/// scorecards of the suppliers.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/srm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementSrmController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Reads the SRM dashboard: the purchasing pipeline, the spend of a period (the start of the year to today by default) and the
    /// best and worst rated suppliers.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dashboard.</returns>
    [HttpGet("dashboard", Name = "procurement.srm.dashboard")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<SrmDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dashboard([FromServices] IValidator<GetSrmDashboardQuery> validator, CancellationToken cancellationToken)
    {
        var query = await ProcurementPeriodPayload.Parse(Request.Query, body: null)
            .EnsureAsync(input => new GetSrmDashboardQuery(input), validator, cancellationToken)
            .ConfigureAwait(false);
        var dashboard = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.srm_dashboard_retrieved", "SRM dashboard retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dashboard, message));
    }

    /// <summary>
    /// Pages the ratings of the suppliers active in a period: "search", "tier", "sort", "direction", "page" and "per_page".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of ratings.</returns>
    [HttpGet("scorecards", Name = "procurement.srm.scorecards")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SrmSupplierRatingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Scorecards(CancellationToken cancellationToken)
    {
        var page = await mediator.Send(ProcurementInsightsHttp.ReadScorecards(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.srm_scorecards_retrieved", "SRM scorecards retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(page, message));
    }
}
