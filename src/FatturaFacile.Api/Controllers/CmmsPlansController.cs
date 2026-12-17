// <copyright file="CmmsPlansController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Cmms;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Cmms.Plans;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Preventive maintenance plans, their schedule and work order generation.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/cmms/plans")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CmmsPlansController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "cmms";

    /// <summary>Lists the plans.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "cmms.plans.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CmmsPlanDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var filters = new CmmsPlanFilters
        {
            AssetId = Guid.TryParse(Text("asset_id"), out var asset) ? asset : null,
            TriggerType = Text("trigger_type"),
            IsActive = Flag("is_active"),
            Search = Text("search") ?? Text("q"),
        };
        var result = await mediator.Send(new ListCmmsPlansQuery(GridRequestReader.Read(Request.Query), filters), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("cmms.message.plans", "Maintenance plans", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Reads the schedule between two dates.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("calendar", Name = "cmms.plans.calendar")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CmmsCalendarItemDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Calendar(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCmmsPlanCalendarQuery(Day("from"), Day("to")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.plans", "Maintenance plans", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Generates the work orders of the plans that are due.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("evaluate", Name = "cmms.plans.evaluate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsPlanEvaluationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Evaluate(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new EvaluateCmmsPlansCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.plans_evaluated", "Plans evaluated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a plan.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "cmms.plans.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsPlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCmmsPlanCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CmmsPlanPayload.Create(body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.plan_saved", "Maintenance plan saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Reads a plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "cmms.plans.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CmmsPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCmmsPlanQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.plan", "Maintenance plan", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "cmms.plans.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCmmsPlanCommand> validator, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CmmsPlanPayload.Update(id, body, validator), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.plan_saved", "Maintenance plan saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a plan without open work order.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "cmms.plans.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCmmsPlanCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.plan_deleted", "Maintenance plan deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Generates the work order of a plan now.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/generate", Name = "cmms.plans.generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CmmsWorkOrderDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Generate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GenerateCmmsWorkOrderCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("cmms.message.work_order_saved", "Work order saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;

    private bool? Flag(string key) => Text(key) switch
    {
        null => null,
        "1" => true,
        "0" => false,
        var value => bool.TryParse(value, out var flag) ? flag : null,
    };

    private DateOnly? Day(string key) => DateOnly.TryParse(Text(key), CultureInfo.InvariantCulture, out var day) ? day : null;
}
