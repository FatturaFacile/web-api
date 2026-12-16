// <copyright file="CreditInsuranceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CreditManagement;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CreditManagement.Insurance;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The credit insurance policies and the covers granted per customer, module "credit-management".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/credit-management")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CreditInsuranceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CreditScorecardController.Module;

    /// <summary>Lists the insurance policies, the latest start first. Query filter: status.</summary>
    /// <param name="status">Keeps one status: active or cancelled.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of policies with what is granted under each, or the distinct values of a column.</returns>
    [HttpGet("insurance-policies", Name = "credit-management.insurance-policies.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InsurancePolicyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Policies([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListInsurancePoliciesQuery(GridRequestReader.Read(Request.Query), status), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records a policy; it is active unless a status is sent. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved policy.</returns>
    [HttpPost("insurance-policies", Name = "credit-management.insurance-policies.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InsurancePolicyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StorePolicy([FromBody] JsonElement body, [FromServices] IValidator<CreateInsurancePolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.PolicyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.insurance_policy_saved", "The insurance policy was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets a policy with the covers granted under it.</summary>
    /// <param name="id">The policy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The policy with what is granted under it.</returns>
    [HttpGet("insurance-policies/{id:guid}", Name = "credit-management.insurance-policies.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InsurancePolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowPolicy(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetInsurancePolicyQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Changes a policy; only the fields that are sent change. The policy must end after it starts and its total cover cannot be
    /// under the covers already granted. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The policy.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved policy.</returns>
    [HttpPut("insurance-policies/{id:guid}", Name = "credit-management.insurance-policies.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InsurancePolicyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdatePolicy(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateInsurancePolicyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.PolicyChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.insurance_policy_saved", "The insurance policy was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a policy that has no cover (soft delete); a policy with covers is cancelled instead.</summary>
    /// <param name="id">The policy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("insurance-policies/{id:guid}", Name = "credit-management.insurance-policies.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DestroyPolicy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteInsurancePolicyCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>
    /// Records the cover the insurer grants on a customer under a policy in force; it is granted unless a status is sent. A customer has
    /// one requested or granted cover per policy and the granted covers stay within the total cover. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="id">The policy.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved cover.</returns>
    [HttpPost("insurance-policies/{id:guid}/covers", Name = "credit-management.insurance-policies.covers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InsuranceCoverDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreCover(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateInsuranceCoverCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.CoverAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.insurance_cover_saved", "The insurance cover was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the insurance covers, the latest first. Query filters: policy_id, customer_id, status.</summary>
    /// <param name="policyId">Keeps one policy.</param>
    /// <param name="customerId">Keeps one customer.</param>
    /// <param name="status">Keeps one status: requested, granted, refused or withdrawn.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of covers with the name of their customer, or the distinct values of a column.</returns>
    [HttpGet("insurance-covers", Name = "credit-management.insurance-covers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InsuranceCoverDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Covers(
        [FromQuery(Name = "policy_id")] string? policyId,
        [FromQuery(Name = "customer_id")] string? customerId,
        [FromQuery(Name = "status")] string? status,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListInsuranceCoversQuery(GridRequestReader.Read(Request.Query), policyId, customerId, status), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Changes a cover; only the fields that are sent change and the customer cannot change. Send an "Idempotency-Key" header to
    /// make retries safe.
    /// </summary>
    /// <param name="id">The cover.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved cover.</returns>
    [HttpPut("insurance-covers/{id:guid}", Name = "credit-management.insurance-covers.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InsuranceCoverDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateCover(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateInsuranceCoverCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditManagementPayload.CoverChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("credit_management.messages.insurance_cover_saved", "The insurance cover was saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a cover (soft delete).</summary>
    /// <param name="id">The cover.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("insurance-covers/{id:guid}", Name = "credit-management.insurance-covers.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyCover(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteInsuranceCoverCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private async Task<IActionResult> ListedAsync<T>(FatturaFacile.Application.Grid.GridResult<T> result, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("credit_management.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
