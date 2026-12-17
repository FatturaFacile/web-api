// <copyright file="QualityMaintenanceEightDController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.QualityMaintenance;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>8D problem solving reports.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/qmc/eight-d")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityMaintenanceEightDController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality_maintenance";

    /// <summary>Lists the reports.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A page of reports.</returns>
    [HttpGet(Name = "qmc.eight-d.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EightDDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
        Guid? Id(string key) => Guid.TryParse(Text(key), out var id) ? id : null;
        var filters = new EightDFilters
        {
            Status = Text("status"),
            Kind = Text("kind"),
            Origin = Text("origin"),
            LeaderId = Id("leader_id"),
            NcrId = Id("ncr_id"),
            Overdue = string.Equals(Text("overdue"), "1", StringComparison.Ordinal) || string.Equals(Text("overdue"), "true", StringComparison.OrdinalIgnoreCase),
            Search = Text("q"),
        };
        var result = await mediator.Send(new ListEightDReportsQuery(GridRequestReader.Read(Request.Query), filters), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("qmc.message.eight_d_reports", "8D reports", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Opens a report.</summary>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The report.</returns>
    [HttpPost(Name = "qmc.eight-d.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EightDDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<OpenEightDReportCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcEightDPayload.OpeningAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.eight_d_opened", "8D report opened", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a report.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The report.</returns>
    [HttpGet("{id:guid}", Name = "qmc.eight-d.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEightDReportQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.eight_d", "8D report", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the header of an active report.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The report.</returns>
    [HttpPut("{id:guid}", Name = "qmc.eight-d.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateEightDReportCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcEightDPayload.ChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.eight_d_saved", "8D report saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves the data of a discipline.</summary>
    /// <param name="id">The id.</param>
    /// <param name="n">The discipline.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The report.</returns>
    [HttpPut("{id:guid}/disciplines/{n:int:range(1,8)}", Name = "qmc.eight-d.discipline")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Discipline(Guid id, int n, [FromBody] JsonElement body, [FromServices] IValidator<SaveEightDDisciplineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcEightDPayload.DisciplineAsync(id, n, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.eight_d_saved", "8D report saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Advances to the next discipline.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The report.</returns>
    [HttpPost("{id:guid}/advance", Name = "qmc.eight-d.advance")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Advance(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AdvanceEightDReportCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.eight_d_advanced", "8D report advanced", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds an action.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The action.</returns>
    [HttpPost("{id:guid}/actions", Name = "qmc.eight-d.actions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EightDActionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddAction(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AddEightDActionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcEightDPayload.ActionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.eight_d_action_saved", "Action saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes an open action.</summary>
    /// <param name="id">The report.</param>
    /// <param name="aid">The action.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The changed action.</returns>
    [HttpPut("{id:guid}/actions/{aid:guid}", Name = "qmc.eight-d.actions.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EightDActionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateAction(Guid id, Guid aid, [FromBody] JsonElement body, [FromServices] IValidator<UpdateEightDActionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcEightDPayload.ActionChangeAsync(id, aid, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.eight_d_action_saved", "Action saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Completes an action.</summary>
    /// <param name="id">The report.</param>
    /// <param name="aid">The action.</param>
    /// <param name="body">The optional evidence.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The completed action.</returns>
    [HttpPost("{id:guid}/actions/{aid:guid}/complete", Name = "qmc.eight-d.actions.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EightDActionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CompleteAction(Guid id, Guid aid, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<CompleteEightDActionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcEightDPayload.ActionCompletionAsync(id, aid, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.eight_d_action_completed", "Action completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records whether the corrective actions worked.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The result.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/verify-effectiveness", Name = "qmc.eight-d.verify")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> VerifyEffectiveness(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<VerifyEightDEffectivenessCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcEightDPayload.VerificationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.eight_d_effectiveness_checked", "Effectiveness checked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Signs off and closes the report and its non-conformities.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The optional notes.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/close", Name = "qmc.eight-d.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<CloseEightDReportCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcEightDPayload.ClosureAsync(id, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.eight_d_closed", "8D report closed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Cancels an active report.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The optional reason.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/cancel", Name = "qmc.eight-d.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EightDDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<CancelEightDReportCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcEightDPayload.CancellationAsync(id, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.eight_d_cancelled", "8D report cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
