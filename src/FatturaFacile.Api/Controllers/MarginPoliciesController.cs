// <copyright file="MarginPoliciesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Pricing;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Pricing.MarginPolicies;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The minimum margin policies (global, category, product or price list), module "pricing" (Laravel
/// "MarginPolicyController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pricing/margin-policies")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MarginPoliciesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Resource = "margin_policy";

    /// <summary>Lists the margin policies as a grid page, newest first; the scope and the scoped record narrow the list.</summary>
    /// <param name="scope">The scope to keep.</param>
    /// <param name="scopeId">The scoped record to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of policies, or the distinct values of a column.</returns>
    [HttpGet("", Name = "pricing.margin-policies.index")]
    [ModuleAccess(PricingItemsController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MarginPolicyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "scope")] string? scope,
        [FromQuery(Name = "scope_id")] Guid? scopeId,
        CancellationToken cancellationToken)
    {
        var query = new ListMarginPoliciesQuery(GridRequestReader.Read(Request.Query), scope, scopeId);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a margin policy. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created policy.</returns>
    [HttpPost("", Name = "pricing.margin-policies.store")]
    [ModuleAccess(PricingItemsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MarginPolicyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveMarginPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PricingPayload.MarginPolicyAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var policy = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("pricing.margin-policies.show", new { id = policy.Id, version = "1" }, ApiResponse.Success(policy, message));
    }

    /// <summary>Gets a margin policy.</summary>
    /// <param name="id">The policy identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    [HttpGet("{id:guid}", Name = "pricing.margin-policies.show")]
    [ModuleAccess(PricingItemsController.Module)]
    [ProducesResponseType<ApiResponse<MarginPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var policy = await mediator.Send(new GetMarginPolicyQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, message));
    }

    /// <summary>Updates the supplied fields of a margin policy.</summary>
    /// <param name="id">The policy identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated policy.</returns>
    [HttpPut("{id:guid}", Name = "pricing.margin-policies.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(PricingItemsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MarginPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveMarginPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PricingPayload.MarginPolicyAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var policy = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, message));
    }

    /// <summary>Deletes a margin policy.</summary>
    /// <param name="id">The policy identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "pricing.margin-policies.destroy")]
    [ModuleAccess(PricingItemsController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteMarginPolicyCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
