// <copyright file="ReturnsGradingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Returns;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Returns.Grading;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The grading inspections and the refurbished (B-stock) items of the returns module (Laravel "ReturnGradingController"): grading a
/// returned unit with photo evidence, and completing the reconditioning work order of a refurbished unit.
/// Send an "Idempotency-Key" header on the changes to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ReturnsModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReturnsGradingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the grading inspections as a grid page, the latest first.</summary>
    /// <param name="filters">The optional filter: grade.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of inspections, or the distinct values of a column.</returns>
    [HttpGet("grading-inspections", Name = "returns.grading-inspections.index")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ReturnGradingInspectionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> IndexInspections([FromQuery] GradeFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(new ListGradingInspectionsQuery(GridRequestReader.Read(Request.Query), filters.Grade), cancellationToken);
    }

    /// <summary>Records the inspection and grading of a returned unit; at least one photo is mandatory.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The inspection.</returns>
    [HttpPost("grading-inspections", Name = "returns.grading-inspections.store")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReturnGradingInspectionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreInspection([FromBody] JsonElement body, [FromServices] IValidator<RecordGradingInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GradingPayload.InspectionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var created = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.grading_recorded", "The inspection was recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(created, message));
    }

    /// <summary>Lists the refurbished and B-stock items as a grid page, the newest first.</summary>
    /// <param name="filters">The optional filter: grade.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of refurbished items, or the distinct values of a column.</returns>
    [HttpGet("refurbished-items", Name = "returns.refurbished-items.index")]
    [ModuleAccess(ReturnsModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RefurbishedItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> IndexRefurbished([FromQuery] GradeFilterQuery filters, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filters);
        return ListAsync(new ListRefurbishedItemsQuery(GridRequestReader.Read(Request.Query), filters.Grade), cancellationToken);
    }

    /// <summary>Completes or updates the reconditioning work order of a refurbished item.</summary>
    /// <param name="id">The refurbished item.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated refurbished item.</returns>
    [HttpPost("refurbished-items/{id:guid}/complete-work-order", Name = "returns.refurbished-items.complete-work-order")]
    [ModuleAccess(ReturnsModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RefurbishedItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CompleteWorkOrder(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CompleteWorkOrderCommand> validator, CancellationToken cancellationToken)
    {
        var command = await GradingPayload.WorkOrderAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var item = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("returns.messages.work_order_completed", "The work order was updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(item, message));
    }

    private async Task<IActionResult> ListAsync<T>(IRequest<GridResult<T>> query, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("returns.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
