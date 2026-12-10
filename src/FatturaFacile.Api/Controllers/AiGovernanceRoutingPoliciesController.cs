// <copyright file="AiGovernanceRoutingPoliciesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AiGovernance;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AiGovernance.Common;
using FatturaFacile.Application.AiGovernance.RoutingPolicies;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The rules of the sovereign model router and the connection test (module "ai_governance": read for GET, write otherwise).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ai-governance/routing-policies")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AiGovernanceRoutingPoliciesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the routing rules by data sensitivity class and feature; filter by "data_sensitivity_class", "feature_module" and
    /// "is_active". A company that never opened the settings gets the baseline rules first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rules.</returns>
    [HttpGet("", Name = "ai-governance.routing-policies.index")]
    [ModuleAccess(AiGovernanceModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RoutingPolicyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var rules = await mediator.Send(AiGovernanceQueries.RoutingPolicies(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rules, message));
    }

    /// <summary>
    /// Adds a routing rule; it is refused when it would send confidential data to a model that is not sovereign. The key of the
    /// provider ("api_key") is write only: it is stored protected and never returned. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rule.</returns>
    [HttpPost("", Name = "ai-governance.routing-policies.store")]
    [ModuleAccess(AiGovernanceModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RoutingPolicyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateRoutingPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiGovernancePayload.CreateRoutingPolicyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.routing_saved", "The routing rule was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(rule, message));
    }

    /// <summary>Reads a routing rule.</summary>
    /// <param name="id">The rule to read.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The routing rule.</returns>
    [HttpGet("{id:guid}", Name = "ai-governance.routing-policies.show")]
    [ModuleAccess(AiGovernanceModule.Name)]
    [ProducesResponseType<ApiResponse<RoutingPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var rule = await mediator.Send(new GetRoutingPolicyQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>
    /// Changes a routing rule; only the fields that are sent change, and an empty "api_key" keeps the stored key. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The rule.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved rule.</returns>
    [HttpPut("{id:guid}", Name = "ai-governance.routing-policies.update")]
    [ModuleAccess(AiGovernanceModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RoutingPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateRoutingPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AiGovernancePayload.UpdateRoutingPolicyAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var rule = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.routing_saved", "The routing rule was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rule, message));
    }

    /// <summary>Removes a routing rule.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("{id:guid}", Name = "ai-governance.routing-policies.destroy")]
    [ModuleAccess(AiGovernanceModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRoutingPolicyCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.routing_deleted", "The routing rule was removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Tests the connection of the primary route of a rule, and of its fallback, with a one word prompt that carries no business data.</summary>
    /// <param name="id">The rule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether every route answered, and the result of each.</returns>
    [HttpPost("{id:guid}/test", Name = "ai-governance.routing-policies.test")]
    [ModuleAccess(AiGovernanceModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RoutingTestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Test(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TestRoutingPolicyCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ai_governance.messages.routing_tested", "The routing rule was tested.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
