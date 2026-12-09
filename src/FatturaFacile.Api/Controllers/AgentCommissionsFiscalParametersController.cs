// <copyright file="AgentCommissionsFiscalParametersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AgentCommissions;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.FiscalParameters;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Enasarco, FIRR, withholding and VAT parameters: the seeded statutory defaults and the overrides of the company.
/// Reading follows the read ability of the module; saving and removing an override is a settlement ability.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/agent-commissions/fiscal-parameters")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AgentCommissionsFiscalParametersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the statutory defaults and the overrides of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parameters by code, mandate and year.</returns>
    [HttpGet("", Name = "agent-commissions.fiscal-parameters.index")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FiscalParameterDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var parameters = await mediator.Send(new ListFiscalParametersQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(parameters));
    }

    /// <summary>Saves the override of a fiscal parameter: the row of the same code, mandate and year is updated, else created.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The override.</returns>
    [HttpPut("", Name = "agent-commissions.fiscal-parameters.save")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Settle, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalParameterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Save([FromBody] JsonElement body, [FromServices] IValidator<SaveFiscalParameterCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AgentCommissionsPayload.SaveFiscalParameterAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var parameter = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("agent_commissions.messages.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(parameter, message));
    }

    /// <summary>Removes the override of a fiscal parameter, so that the statutory default applies again.</summary>
    /// <param name="id">The override.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer; a statutory default is not found.</returns>
    [HttpDelete("{id:guid}", Name = "agent-commissions.fiscal-parameters.destroy")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Settle, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteFiscalParameterCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("agent_commissions.messages.deleted", "Item deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
