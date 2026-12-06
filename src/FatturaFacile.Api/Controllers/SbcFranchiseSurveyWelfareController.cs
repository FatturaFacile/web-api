// <copyright file="SbcFranchiseSurveyWelfareController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SalesBoundedContext;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.BoundedContext.FranchisingAffiliates;
using FatturaFacile.Application.Sales.BoundedContext.Surveys;
using FatturaFacile.Application.Sales.BoundedContext.WelfareConventions;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Franchising affiliates, surveys and welfare conventions (Laravel "FranchiseSurveyWelfareController"), module "sales_bounded_context". Every list uses the grid protocol and every record belongs to the active tenant.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales-bounded-context")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SbcFranchiseSurveyWelfareController(ISender mediator, ResourceMessages messages) : SbcControllerBase(mediator, messages)
{
    /// <summary>
    /// Lists the franchising affiliate records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("franchising-affiliates", Name = "sales-bounded-context.franchising-affiliates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcFranchisingAffiliateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> AffiliatesIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcFranchisingAffiliateDto>("sbc_franchising_affiliate", cancellationToken);

    /// <summary>
    /// Calculates the royalties of a franchising affiliate ("POST /api/v1/sales-bounded-context/franchising-affiliates"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("franchising-affiliates", Name = "sales-bounded-context.franchising-affiliates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcFranchisingAffiliateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AffiliatesStore([FromBody] JsonElement body, [FromServices] IValidator<CalculateFranchisingRoyaltyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CalculateFranchisingRoyaltyPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_franchising_affiliate", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the post-delivery survey records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("surveys", Name = "sales-bounded-context.surveys.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcPostDeliverySurveyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> SurveysIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcPostDeliverySurveyDto>("sbc_survey", cancellationToken);

    /// <summary>
    /// Records an NPS, CSAT and CES survey ("POST /api/v1/sales-bounded-context/surveys"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("surveys", Name = "sales-bounded-context.surveys.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcPostDeliverySurveyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SurveysStore([FromBody] JsonElement body, [FromServices] IValidator<RecordPostDeliverySurveyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RecordPostDeliverySurveyPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_survey", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the corporate welfare convention records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("welfare-conventions", Name = "sales-bounded-context.welfare-conventions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcCorporateWelfareConventionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> WelfareIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcCorporateWelfareConventionDto>("sbc_welfare_convention", cancellationToken);

    /// <summary>
    /// Processes a corporate welfare split billing ("POST /api/v1/sales-bounded-context/welfare-conventions"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("welfare-conventions", Name = "sales-bounded-context.welfare-conventions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcCorporateWelfareConventionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> WelfareStore([FromBody] JsonElement body, [FromServices] IValidator<ProcessWelfareSplitBillingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProcessWelfareSplitBillingPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_welfare_convention", cancellationToken).ConfigureAwait(false);
    }
}
