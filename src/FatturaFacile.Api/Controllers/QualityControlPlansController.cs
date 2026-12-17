// <copyright file="QualityControlPlansController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Quality;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Quality.ControlPlans;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Control plans, sampling preview and lookups of quality inspection.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/quality")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityControlPlansController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality";

    /// <summary>Lists the enumerations.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("inspection-lookups", Name = "quality.inspection.lookups")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InspectionLookupsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Lookups(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetInspectionLookupsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.inspection_lookups", "Inspection lookups", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Previews an ISO 2859-1 sampling plan.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("control-plans-aql", Name = "quality.control-plans.aql")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SamplingPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Aql(CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } sent ? sent : null;
        int? lotSize = int.TryParse(Text("lot_size"), NumberStyles.None, CultureInfo.InvariantCulture, out var size) ? size : null;
        decimal? aql = decimal.TryParse(Text("aql"), NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : null;
        var level = Text("level");
        var result = await mediator.Send(new PreviewSamplingPlanQuery(lotSize, aql, level), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.sampling_plan", "Sampling plan", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the control plans.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("control-plans", Name = "quality.control-plans.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ControlPlanDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
        Guid? Id(string key) => Guid.TryParse(Request.Query[key], out var id) ? id : null;
        bool? active = Text("active") switch
        {
            "1" or "true" => true,
            "0" or "false" => false,
            _ => null,
        };
        var query = new ListControlPlansQuery(GridRequestReader.Read(Request.Query), Text("stage"), Id("product_id"), Id("product_category_id"), active, Text("q"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("quality.message.control_plans", "Control plans", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a control plan.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("control-plans", Name = "quality.control-plans.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ControlPlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateControlPlanCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityControlPlanPayload.CreationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.control_plan_saved", "Control plan saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a control plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("control-plans/{id:guid}", Name = "quality.control-plans.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ControlPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetControlPlanQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.control_plan", "Control plan", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a control plan; parameters only while no inspection used it.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("control-plans/{id:guid}", Name = "quality.control-plans.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ControlPlanDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateControlPlanCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityControlPlanPayload.ChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.control_plan_saved", "Control plan saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a control plan that no inspection used.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("control-plans/{id:guid}", Name = "quality.control-plans.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteControlPlanCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Creates the next version of a control plan.</summary>
    /// <param name="id">The plan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("control-plans/{id:guid}/new-version", Name = "quality.control-plans.version")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ControlPlanDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> NewVersion(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new NewControlPlanVersionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.control_plan_saved", "Control plan saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
