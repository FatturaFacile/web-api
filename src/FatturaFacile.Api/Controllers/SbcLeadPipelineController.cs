// <copyright file="SbcLeadPipelineController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SalesBoundedContext;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.BoundedContext.Leads;
using FatturaFacile.Application.Sales.BoundedContext.Opportunities;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Leads and opportunity forecasts (Laravel "LeadPipelineController"), module "sales_bounded_context". Every list uses the grid protocol and every record belongs to the active tenant.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales-bounded-context")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SbcLeadPipelineController(ISender mediator, ResourceMessages messages) : SbcControllerBase(mediator, messages)
{
    /// <summary>
    /// Lists the omnichannel lead records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("leads", Name = "sales-bounded-context.leads.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcOmnichannelLeadDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> LeadsIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcOmnichannelLeadDto>("sbc_lead", cancellationToken);

    /// <summary>
    /// Captures and scores an omnichannel lead ("POST /api/v1/sales-bounded-context/leads"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("leads", Name = "sales-bounded-context.leads.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcOmnichannelLeadDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LeadsStore([FromBody] JsonElement body, [FromServices] IValidator<CaptureLeadCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CaptureLeadPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_lead", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the opportunity forecast records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("opportunities", Name = "sales-bounded-context.opportunities.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcOpportunityForecastDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> OpportunitiesIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcOpportunityForecastDto>("sbc_opportunity", cancellationToken);

    /// <summary>
    /// Stores an opportunity and its forecast ("POST /api/v1/sales-bounded-context/opportunities"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("opportunities", Name = "sales-bounded-context.opportunities.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcOpportunityForecastDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> OpportunitiesStore([FromBody] JsonElement body, [FromServices] IValidator<StoreOpportunityForecastCommand> validator, CancellationToken cancellationToken)
    {
        var command = await StoreOpportunityForecastPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_opportunity", cancellationToken).ConfigureAwait(false);
    }
}
