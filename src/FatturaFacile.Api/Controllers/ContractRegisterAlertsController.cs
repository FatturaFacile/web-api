// <copyright file="ContractRegisterAlertsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ContractRegister.Alerts;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The alerts of the contract register, module "contracts" (Laravel "ContractRegisterController::alerts"): the notice deadlines and
/// the end dates that come close, which a person acknowledges.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contract-register/alerts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContractRegisterAlertsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>Lists the alerts of the contracts, soonest first; the open ones unless the legacy filter "status" asks for others.</summary>
    /// <param name="status">The state to keep: open (the default) or acknowledged.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of alerts, or the distinct values of a column.</returns>
    [HttpGet("", Name = "contract-register.alerts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContractAlertDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListContractAlertsQuery(GridRequestReader.Read(Request.Query), status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("contract_register.messages.alerts_retrieved", "Alerts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Acknowledges an alert. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The alert.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The acknowledged alert.</returns>
    [HttpPost("{id:guid}/acknowledge", Name = "contract-register.alerts.acknowledge")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractAlertDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Acknowledge(Guid id, CancellationToken cancellationToken)
    {
        var alert = await mediator.Send(new AcknowledgeContractAlertCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.alert_acknowledged", "Alert acknowledged", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(alert, message));
    }
}
