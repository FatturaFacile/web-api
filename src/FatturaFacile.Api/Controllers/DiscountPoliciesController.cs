// <copyright file="DiscountPoliciesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sales;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Pricing;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The discount policies (promotions) of the sales cycle (Laravel "SalesPricingController", module "invoicing"): the list is
/// not paged and runs by priority; creating, updating and deleting a policy is reserved to the sales managers.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/discount-policies")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DiscountPoliciesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the discount policies by priority, then by code, with their rules.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policies.</returns>
    [HttpGet("", Name = "sales.discount-policies.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DiscountPolicyDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var policies = await mediator.Send(new ListDiscountPoliciesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.discount_policies_list", "Discount policies retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policies, message));
    }

    /// <summary>
    /// Creates a discount policy with its rules (sales managers only). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The policy fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created policy.</returns>
    [HttpPost("", Name = "sales.discount-policies.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DiscountPolicyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveDiscountPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var payload = DiscountPolicyPayload.Parse(body);
        var policy = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id: null), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.discount_policy_created", "Discount policy created", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("sales.discount-policies.show", new { id = policy.Id, version = "1" }, ApiResponse.Success(policy, message));
    }

    /// <summary>
    /// Gets a discount policy with its rules.
    /// </summary>
    /// <param name="id">The policy identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy.</returns>
    [HttpGet("{id:guid}", Name = "sales.discount-policies.show")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<DiscountPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var policy = await mediator.Send(new GetDiscountPolicyQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.discount_policy_retrieved", "Discount policy retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, message));
    }

    /// <summary>
    /// Updates the supplied fields of a discount policy; supplied rules replace the stored ones (sales managers only).
    /// </summary>
    /// <param name="id">The policy identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated policy.</returns>
    [HttpPut("{id:guid}", Name = "sales.discount-policies.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DiscountPolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveDiscountPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var payload = DiscountPolicyPayload.Parse(body);
        var policy = await mediator.Send(await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.discount_policy_updated", "Discount policy updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(policy, message));
    }

    /// <summary>
    /// Deletes a discount policy and its rules (sales managers only).
    /// </summary>
    /// <param name="id">The policy identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("{id:guid}", Name = "sales.discount-policies.destroy")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteDiscountPolicyCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.discount_policy_deleted", "Discount policy deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
