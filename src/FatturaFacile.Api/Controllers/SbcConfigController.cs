// <copyright file="SbcConfigController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.BoundedContext.Overview;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The configuration and the pipeline overview of the sales bounded context (Laravel "SalesBoundedContextConfigController",
/// module "sales_bounded_context").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales-bounded-context")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SbcConfigController(ISender mediator, ResourceMessages messages) : SbcControllerBase(mediator, messages)
{
    /// <summary>
    /// Gets the localized interface texts, the example values and the option lists of the sales bounded context screens.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration.</returns>
    [HttpGet("config", Name = "sales-bounded-context.config")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SbcConfigDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Config(CancellationToken cancellationToken)
    {
        var config = await Mediator.Send(new GetSalesBoundedContextConfigQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(config, await Messages.TranslateAsync("sales_bounded_context.messages.config", "Sales bounded context configuration retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Gets the omnichannel pipeline overview: counts and totals of the records of the active tenant.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overview.</returns>
    [HttpGet("overview", Name = "sales-bounded-context.overview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SbcOverviewDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Overview(CancellationToken cancellationToken)
    {
        var overview = await Mediator.Send(new GetSalesBoundedContextOverviewQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(overview, await Messages.TranslateAsync("sales_bounded_context.messages.overview", "Sales bounded context overview retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }
}
