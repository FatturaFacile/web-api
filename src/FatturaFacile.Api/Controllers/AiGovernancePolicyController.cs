// <copyright file="AiGovernancePolicyController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AiGovernance;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Application.AiGovernance.Policy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The AI governance and PII redaction settings of the company (module "ai_governance": read for GET, write otherwise).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai-governance/policy")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiGovernancePolicyController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Reads the settings. A company that never opened them gets the safe defaults: strict redaction, human review for accounting,
    /// tax and HR, CH and EU only.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    [HttpGet("", Name = "ai-governance.policy.show")]
    [ModuleAccess(AiGovernanceModule.Name)]
    [ProducesResponseType<ApiResponse<PolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var policy = await mediator.Send(new GetPolicyQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, message));
    }

    /// <summary>
    /// Changes the redaction mode, vault TTL, detectors, human review rules, zero data retention and regions; only the fields that
    /// are sent change. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    [HttpPut("", Name = "ai-governance.policy.update")]
    [ModuleAccess(AiGovernanceModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update([FromBody] JsonElement body, [FromServices] IValidator<UpdatePolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiGovernancePayload.UpdatePolicyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var policy = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.policy_saved", "The AI governance policy was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, message));
    }
}
