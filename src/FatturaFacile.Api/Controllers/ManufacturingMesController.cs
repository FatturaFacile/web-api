// <copyright file="ManufacturingMesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ShopFloor;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.ShopFloor.Mes;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The MES operator board: board, phase lifecycle, declarations and lot consumption.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/manufacturing/mes")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ManufacturingMesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "manufacturing";

    /// <summary>The board of a work center.</summary>
    /// <param name="workCenterId">The work center.</param>
    /// <param name="operatorId">The operator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The board.</returns>
    [HttpGet("board", Name = "manufacturing.mes.board")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MesBoardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Board([FromQuery(Name = "work_center_id")] string? workCenterId, [FromQuery(Name = "operator_id")] string? operatorId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMesBoardQuery(workCenterId, operatorId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.mes_board", "Operator board", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The traceability of a phase.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The traceability.</returns>
    [HttpGet("phases/{id:guid}/traceability", Name = "manufacturing.mes.traceability")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MesTraceabilityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Traceability(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMesTraceabilityQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.mes_traceability", "Phase traceability", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Takes an operation over.</summary>
    /// <param name="body">The body.</param>
    /// <param name="idempotencyKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated phase.</returns>
    [HttpPost("phases/take-over", Name = "manufacturing.mes.take_over")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MesPhaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TakeOver([FromBody] JsonElement body, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, [FromServices] IValidator<TakeOverPhaseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShopFloorPayload.TakeOverAsync(body, idempotencyKey, validator, cancellationToken).ConfigureAwait(false);
        return await PhaseAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Starts the setup.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="idempotencyKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated phase.</returns>
    [HttpPost("phases/{id:guid}/start-setup", Name = "manufacturing.mes.start_setup")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MesPhaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StartSetup(Guid id, [FromBody] JsonElement body, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, [FromServices] IValidator<StartSetupCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShopFloorPayload.StartSetupAsync(id, body, idempotencyKey, validator, cancellationToken).ConfigureAwait(false);
        return await PhaseAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Starts machining or switches the machine mode.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="idempotencyKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated phase.</returns>
    [HttpPost("phases/{id:guid}/start-production", Name = "manufacturing.mes.start_production")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MesPhaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StartProduction(Guid id, [FromBody] JsonElement body, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, [FromServices] IValidator<StartProductionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShopFloorPayload.StartProductionAsync(id, body, idempotencyKey, validator, cancellationToken).ConfigureAwait(false);
        return await PhaseAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Suspends the phase.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="idempotencyKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated phase.</returns>
    [HttpPost("phases/{id:guid}/suspend", Name = "manufacturing.mes.suspend")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MesPhaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Suspend(Guid id, [FromBody] JsonElement body, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, [FromServices] IValidator<SuspendPhaseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShopFloorPayload.SuspendAsync(id, body, idempotencyKey, validator, cancellationToken).ConfigureAwait(false);
        return await PhaseAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Resumes the phase.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="idempotencyKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated phase.</returns>
    [HttpPost("phases/{id:guid}/resume", Name = "manufacturing.mes.resume")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MesPhaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resume(Guid id, [FromBody] JsonElement body, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, [FromServices] IValidator<ResumePhaseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShopFloorPayload.ResumeAsync(id, body, idempotencyKey, validator, cancellationToken).ConfigureAwait(false);
        return await PhaseAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Declares good and scrapped pieces.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="idempotencyKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated phase.</returns>
    [HttpPost("phases/{id:guid}/declarations", Name = "manufacturing.mes.declarations")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MesPhaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Declare(Guid id, [FromBody] JsonElement body, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, [FromServices] IValidator<DeclareProductionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShopFloorPayload.DeclareAsync(id, body, idempotencyKey, validator, cancellationToken).ConfigureAwait(false);
        return await PhaseAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Registers a consumed lot.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="idempotencyKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated phase.</returns>
    [HttpPost("phases/{id:guid}/material-consumptions", Name = "manufacturing.mes.consumptions")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MesPhaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Consume(Guid id, [FromBody] JsonElement body, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, [FromServices] IValidator<ConsumeMaterialCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShopFloorPayload.ConsumeAsync(id, body, idempotencyKey, validator, cancellationToken).ConfigureAwait(false);
        return await PhaseAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Closes the phase.</summary>
    /// <param name="id">The phase.</param>
    /// <param name="body">The body.</param>
    /// <param name="idempotencyKey">The Idempotency-Key header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated phase.</returns>
    [HttpPost("phases/{id:guid}/close", Name = "manufacturing.mes.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MesPhaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Close(Guid id, [FromBody] JsonElement body, [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey, [FromServices] IValidator<ClosePhaseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ShopFloorPayload.CloseAsync(id, body, idempotencyKey, validator, cancellationToken).ConfigureAwait(false);
        return await PhaseAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> PhaseAsync(MesPhaseDto phase, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("manufacturingApi.message.mes_phase_saved", "Phase updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(phase, message));
    }
}
