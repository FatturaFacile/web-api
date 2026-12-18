// <copyright file="ProjectControlTowerController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProjectManagement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProjectManagement.ControlTower;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Control tower of a project: baseline budget against exposure, work in progress valuations and budget derogations, module "projects".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/projects")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProjectControlTowerController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "projects";

    /// <summary>Shows the control tower of a project.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/control-tower", Name = "projects.control-tower")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ControlTowerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetControlTowerQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.control_tower", "Project Control Tower loaded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows the earned value S-curve of a project, one point per valuation.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/evm/s-curve", Name = "projects.evm.s-curve")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ValuationPointDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SCurve(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetValuationScurveQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.valuation_scurve", "Earned Value S-Curve loaded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Computes the estimate at completion and values the work in progress under the Swiss or Italian standard.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/evm/wip-valuation", Name = "projects.evm.wip-valuation")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WipValuationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> WipValuation(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RunWipValuationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectEvmPayload.ValuationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.wip_valuation_done", "EAC & WIP valuation completed", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Checks a purchase order against the budget of a WBS node; an order over the tolerance is blocked and opens a derogation request.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response: 200 when the order fits, 422 when it is blocked.</returns>
    [HttpPost("{id:guid}/po-budget-check", Name = "projects.po-budget-check")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PoBudgetCheckDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<PoBudgetCheckDto>>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> PoBudgetCheck(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CheckPoBudgetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectEvmPayload.PoCheckAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        if (result.Allowed)
        {
            var allowed = await messages.TranslateAsync("prj.message.po_budget_available", "Budget available", cancellationToken).ConfigureAwait(false);
            return Ok(ApiResponse.Success(result, allowed));
        }

        var blocked = await messages.TranslateAsync("prj.message.po_budget_blocked", "Blocked: budget overrun", cancellationToken).ConfigureAwait(false);
        return UnprocessableEntity(new ApiResponse<PoBudgetCheckDto>(Success: false, blocked, result));
    }

    /// <summary>Approves an extra-budget derogation as an exception.</summary>
    /// <param name="id">The project.</param>
    /// <param name="derogationId">The derogation.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/derogations/{derogationId:guid}/approve", Name = "projects.derogations.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DerogationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ApproveDerogation(Guid id, Guid derogationId, [FromBody] JsonElement? body, [FromServices] IValidator<ApproveDerogationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectEvmPayload.ApproveAsync(id, derogationId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.derogation_approved", "Extra-budget derogation approved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Converts an extra-budget derogation into a change order: the overrun joins the approved variations of the baseline.</summary>
    /// <param name="id">The project.</param>
    /// <param name="derogationId">The derogation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/derogations/{derogationId:guid}/convert-change-order", Name = "projects.derogations.convert-change-order")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DerogationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ConvertDerogation(Guid id, Guid derogationId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ConvertDerogationCommand(id, derogationId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.derogation_converted", "Derogation converted to Change Order", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sets or clears the manual estimate to complete of a baseline cost line.</summary>
    /// <param name="id">The project.</param>
    /// <param name="lineId">The baseline cost line.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPatch("{id:guid}/wbs-lines/{lineId:guid}/etc", Name = "projects.wbs-lines.etc")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BaselineLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> WbsLineEtc(Guid id, Guid lineId, [FromBody] JsonElement body, [FromServices] IValidator<SetWbsLineEtcCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectEvmPayload.LineEtcAsync(id, lineId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.wbs_etc_updated", "WBS ETC override updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
