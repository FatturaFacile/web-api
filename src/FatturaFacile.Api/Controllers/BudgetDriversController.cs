// <copyright file="BudgetDriversController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Budgeting;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Budgeting.Drivers;
using FatturaFacile.Application.Budgeting.Lines;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The planning drivers (quantity times rate) of the budget versions, module "budgeting".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/budgeting")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BudgetDriversController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "budgeting";

    /// <summary>Lists the drivers of a version by name.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("versions/{id:guid}/drivers", Name = "budgeting.drivers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BudgetDriverDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBudgetDriversQuery(id, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("budgetingApi.message.drivers", "Budget drivers", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Adds a driver to a draft version; it writes no line until generated.</summary>
    /// <param name="id">The version.</param>
    /// <param name="body">The driver.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("versions/{id:guid}/drivers", Name = "budgeting.drivers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetDriverDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateBudgetDriverCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetPlanningPayload.CreateDriverAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("budgetingApi.message.driver_saved", "Budget driver saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Generates every active driver of a draft version.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("versions/{id:guid}/generate-drivers", Name = "budgeting.drivers.generate-all")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetDriversGeneratedDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GenerateAll(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GenerateBudgetDriversCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("budgetingApi.message.drivers_generated", "Drivers generated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a driver of a draft version; its lines change when it is generated again.</summary>
    /// <param name="id">The driver.</param>
    /// <param name="body">The changes.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("drivers/{id:guid}", Name = "budgeting.drivers.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetDriverDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateBudgetDriverCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetPlanningPayload.UpdateDriverAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("budgetingApi.message.driver_saved", "Budget driver saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a driver of a draft version with the lines it generated.</summary>
    /// <param name="id">The driver.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("drivers/{id:guid}", Name = "budgeting.drivers.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteBudgetDriverCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Writes the lines of a driver, replacing the ones it wrote before.</summary>
    /// <param name="id">The driver.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("drivers/{id:guid}/generate", Name = "budgeting.drivers.generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BudgetLineDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Generate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GenerateBudgetDriverCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("budgetingApi.message.driver_lines", "Driver lines written", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
