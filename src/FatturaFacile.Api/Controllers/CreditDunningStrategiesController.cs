// <copyright file="CreditDunningStrategiesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CreditManagement;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CreditManagement.Dunning;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The dunning strategies and their steps, module "credit-management".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/credit-management/dunning-strategies")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CreditDunningStrategiesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CreditScorecardController.Module;

    /// <summary>Lists the dunning strategies with their steps, the default one first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of strategies, or the distinct values of a column.</returns>
    [HttpGet(Name = "credit-management.dunning-strategies.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DunningStrategyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDunningStrategiesQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("credit_management.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a strategy with 1 to 20 ordered steps whose days after the due date never go down. The first strategy of a company
    /// is its default; a strategy marked as default takes the mark from the previous one. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved strategy.</returns>
    [HttpPost(Name = "credit-management.dunning-strategies.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DunningStrategyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateDunningStrategyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.StrategyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.dunning_strategy_saved", "The dunning strategy was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets a strategy with its steps.</summary>
    /// <param name="id">The strategy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The strategy with its ordered steps.</returns>
    [HttpGet("{id:guid}", Name = "credit-management.dunning-strategies.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DunningStrategyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDunningStrategyQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Changes a strategy; only the fields that are sent change and steps that are sent replace all the steps, which is refused while an
    /// open case already ran some of them. The default strategy cannot be unmarked. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The strategy.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved strategy.</returns>
    [HttpPut("{id:guid}", Name = "credit-management.dunning-strategies.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DunningStrategyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateDunningStrategyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.StrategyChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.dunning_strategy_saved", "The dunning strategy was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a strategy and its steps (soft delete); refused while an open case works with it.</summary>
    /// <param name="id">The strategy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("{id:guid}", Name = "credit-management.dunning-strategies.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteDunningStrategyCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
