// <copyright file="BudgetGridController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Budgeting;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Budgeting.Audit;
using FatturaFacile.Application.Budgeting.Cells;
using FatturaFacile.Application.Budgeting.Revisions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The grid, the transfers and the audit trail of a budget version, module "budgeting".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/budgeting/versions/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BudgetGridController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "budgeting";

    /// <summary>Reads the grid: account, cost center and project rows against months or quarters.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("grid", Name = "budgeting.versions.grid")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BudgetGridDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBudgetGridQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("budgetingApi.message.grid", "Budget grid", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves cells of the grid of a draft version.</summary>
    /// <param name="id">The version.</param>
    /// <param name="body">The cells.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("grid", Name = "budgeting.versions.grid.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BudgetGridSavedDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Save(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveBudgetGridCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetPlanningPayload.SaveGridAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("budgetingApi.message.grid_saved", "Budget grid saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Moves an amount from one line of a draft to another in the same period.</summary>
    /// <param name="id">The version.</param>
    /// <param name="body">The transfer.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("transfer", Name = "budgeting.versions.transfer")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Transfer(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<TransferBudgetAmountCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BudgetPlanningPayload.TransferAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        _ = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the audit trail of a version, newest first.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("audit", Name = "budgeting.versions.audit")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<BudgetAuditEventDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Audit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListBudgetAuditEventsQuery(id, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("budgetingApi.message.audit", "Audit trail", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
