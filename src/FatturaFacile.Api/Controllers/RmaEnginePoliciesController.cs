// <copyright file="RmaEnginePoliciesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.RmaEngine;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.RmaEngine.Policies;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The return policies of the RMA engine, module "rma_engine" (Laravel "PolicyController"): return window, warranty, restocking fee
/// and default carrier per legal entity. Send an "Idempotency-Key" header on the change to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(RmaEngineModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class RmaEnginePoliciesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the return policies of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policies.</returns>
    [HttpGet("policies", Name = "rma_engine.policies.index")]
    [ModuleAccess(RmaEngineModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RmaPolicyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var policies = await mediator.Send(new ListRmaPoliciesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rma_engine.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policies, message));
    }

    /// <summary>Creates or changes the return policy of a legal entity; only an approver can.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    [HttpPut("policies", Name = "rma_engine.policies.upsert")]
    [ModuleAccess(RmaEngineModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RmaPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Upsert([FromBody] JsonElement body, [FromServices] IValidator<UpsertRmaPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await RmaEnginePayload.PolicyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var policy = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("rma_engine.messages.policy_saved", "The return policy was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, message));
    }
}
