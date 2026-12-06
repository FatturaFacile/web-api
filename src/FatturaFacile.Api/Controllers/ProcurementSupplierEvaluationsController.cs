// <copyright file="ProcurementSupplierEvaluationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Procurement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Procurement.Performance;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The evaluation of a supplier (Laravel "SupplierEvaluationController", "SupplierQualificationController" and
/// "SrmController", module "procurement"): formal and computed evaluations, performance figures, the quarterly scorecard and
/// the SRM rating.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ProcurementModule.Route + "/suppliers/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProcurementSupplierEvaluationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Records a formal evaluation of a supplier; the rating and the approved vendor flag of the supplier follow it. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="body">The evaluation fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluation.</returns>
    [HttpPost("evaluations", Name = "procurement.suppliers.evaluations.store")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SupplierEvaluationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordSupplierEvaluationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SupplierEvaluationPayload.Parse(body).EnsureAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var evaluation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_evaluation_created", "Supplier evaluation recorded successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(evaluation, message));
    }

    /// <summary>
    /// Computes the evaluation of a supplier from its deliveries of a period (the start of the year to today by default) and
    /// records it. The period may be sent in the body or in the query string.
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="body">The optional period and comments.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluation.</returns>
    [HttpPost("evaluations/compute", Name = "procurement.suppliers.evaluations.compute")]
    [ModuleAccess(ProcurementModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ComputedEvaluationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Compute(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ComputeSupplierEvaluationCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ProcurementPeriodPayload.Parse(Request.Query, body)
            .EnsureAsync(input => new ComputeSupplierEvaluationCommand(id, input), validator, cancellationToken)
            .ConfigureAwait(false);
        var evaluation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_evaluation_computed", "Supplier evaluation computed successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(evaluation, message));
    }

    /// <summary>
    /// Computes the performance figures of a supplier over a period (the start of the year to today by default).
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    [HttpGet("performance", Name = "procurement.suppliers.performance")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<SupplierPerformanceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Performance(Guid id, [FromServices] IValidator<GetSupplierPerformanceQuery> validator, CancellationToken cancellationToken)
    {
        var query = await ProcurementPeriodPayload.Parse(Request.Query, body: null)
            .EnsureAsync(input => new GetSupplierPerformanceQuery(id, input), validator, cancellationToken)
            .ConfigureAwait(false);
        var figures = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_performance_retrieved", "Supplier performance retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(figures, message));
    }

    /// <summary>
    /// Computes and stores the quarterly scorecard of a supplier ("year" and "quarter" default to the current ones).
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The scorecard.</returns>
    [HttpGet("scorecard", Name = "procurement.suppliers.scorecard")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<SupplierScorecardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Scorecard(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetSupplierScorecardQuery(id, Text("year"), Text("quarter"));
        var scorecard = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_scorecard_retrieved", "Supplier scorecard retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(scorecard, message));
    }

    /// <summary>
    /// Rates a supplier over a period (the start of the year to today by default).
    /// </summary>
    /// <param name="id">The supplier.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rating.</returns>
    [HttpGet("srm-scorecard", Name = "procurement.suppliers.srm-scorecard")]
    [ModuleAccess(ProcurementModule.Code)]
    [ProducesResponseType<ApiResponse<SrmSupplierRatingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SrmScorecard(Guid id, [FromServices] IValidator<GetSupplierSrmScorecardQuery> validator, CancellationToken cancellationToken)
    {
        var query = await ProcurementPeriodPayload.Parse(Request.Query, body: null)
            .EnsureAsync(input => new GetSupplierSrmScorecardQuery(id, input), validator, cancellationToken)
            .ConfigureAwait(false);
        var rating = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("procurement.messages.supplier_srm_scorecard_retrieved", "Supplier SRM scorecard retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rating, message));
    }

    private string? Text(string name) =>
        Request.Query.TryGetValue(name, out var values) && !string.IsNullOrWhiteSpace(values.ToString()) ? values.ToString() : null;
}
