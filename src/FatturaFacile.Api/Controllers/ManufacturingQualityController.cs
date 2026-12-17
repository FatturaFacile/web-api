// <copyright file="ManufacturingQualityController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ShopControl;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.ShopControl.Quality;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Production quality: inspection plans, inspections and non-conformances.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/manufacturing/quality")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ManufacturingQualityController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "manufacturing";

    /// <summary>The inspection plans.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("plans", Name = "manufacturing.quality.plans")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProductionQualityPlanDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Plans(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListQualityPlansQuery { Grid = GridRequestReader.Read(Request.Query) }, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("manufacturingApi.message.quality_plans", "Inspection plans", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates an inspection plan.</summary>
    /// <param name="body">The plan.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("plans", Name = "manufacturing.quality.plans.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductionQualityPlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreatePlan([FromBody] JsonElement body, [FromServices] IValidator<CreateQualityPlanCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShopControlPayload.PlanAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.quality_plan_saved", "Inspection plan created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>The inspections.</summary>
    /// <param name="productionOrderId">The production order filter.</param>
    /// <param name="inspectionPoint">The point filter.</param>
    /// <param name="status">The status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("inspections", Name = "manufacturing.quality.inspections")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProductionInspectionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Inspections([FromQuery(Name = "production_order_id")] string? productionOrderId, [FromQuery(Name = "inspection_point")] string? inspectionPoint, [FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListInspectionsQuery { Grid = GridRequestReader.Read(Request.Query), ProductionOrderId = productionOrderId, InspectionPoint = inspectionPoint, Status = status }, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("manufacturingApi.message.inspections", "Inspections", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Records an inspection.</summary>
    /// <param name="body">The inspection.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("inspections", Name = "manufacturing.quality.record_inspection")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductionInspectionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RecordInspection([FromBody] JsonElement body, [FromServices] IValidator<RecordInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShopControlPayload.InspectionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.inspection_recorded", "Inspection recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>The non-conformances.</summary>
    /// <param name="status">The status filter.</param>
    /// <param name="severity">The severity filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("non-conformances", Name = "manufacturing.quality.non_conformances")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProductionNonConformanceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> NonConformances([FromQuery(Name = "status")] string? status, [FromQuery(Name = "severity")] string? severity, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListNonConformancesQuery { Grid = GridRequestReader.Read(Request.Query), Status = status, Severity = severity }, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("manufacturingApi.message.non_conformances", "Non-conformances", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Raises a non-conformance outside an inspection.</summary>
    /// <param name="body">The non-conformance.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("non-conformances", Name = "manufacturing.quality.non_conformances.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductionNonConformanceDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateNonConformance([FromBody] JsonElement body, [FromServices] IValidator<RaiseNonConformanceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShopControlPayload.NonConformanceAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.non_conformance_raised", "Non-conformance raised", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Closes a non-conformance with its disposition.</summary>
    /// <param name="id">The non-conformance.</param>
    /// <param name="body">The closure.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("non-conformances/{id:guid}/resolve", Name = "manufacturing.quality.non_conformances.resolve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProductionNonConformanceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resolve(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ResolveNonConformanceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShopControlPayload.ResolveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.non_conformance_closed", "Non-conformance closed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
