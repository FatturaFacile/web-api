// <copyright file="QualityMaintenanceConditionRulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.QualityMaintenance;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.QualityMaintenance.Conditions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Condition monitoring rules.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/qmc/condition-rules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityMaintenanceConditionRulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality_maintenance";

    /// <summary>Lists the condition rules.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "qmc.condition-rules.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConditionRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        bool? active = Text("is_active") is { } flag ? string.Equals(flag, "1", StringComparison.Ordinal) || string.Equals(flag, "true", StringComparison.OrdinalIgnoreCase) : null;
        var query = new ListConditionRulesQuery(GridRequestReader.Read(Request.Query), Id("asset_id"), active, Text("q"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("qmc.message.condition_rules", "Condition rules", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a condition rule.</summary>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "qmc.condition-rules.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConditionRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateConditionRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcConditionPayload.CreationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.condition_rule_saved", "Condition rule saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a condition rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "qmc.condition-rules.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ConditionRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetConditionRuleQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.condition_rule", "Condition rule", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a condition rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "qmc.condition-rules.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConditionRuleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateConditionRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcConditionPayload.ChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.condition_rule_saved", "Condition rule saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a condition rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "qmc.condition-rules.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteConditionRuleCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;

    private Guid? Id(string key) => Guid.TryParse(Text(key), out var id) ? id : null;
}
