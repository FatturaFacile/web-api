// <copyright file="ReceivablesCreditController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Receivables;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Receivables;
using FatturaFacile.Application.Sales.Receivables.Credit;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The credit management of the receivables (Laravel "CreditLimitController"): the credit position of a customer, its credit
/// limits over time, the audited overrides of a credit block, the credit risk and the credit check of an operation.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/receivables")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ReceivablesCreditController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Gets the credit position of a customer: the limit in force, the exposure components, the utilization, the block state
    /// and the overrides (404 for a customer that does not exist in the tenant).
    /// </summary>
    /// <param name="customerId">The customer identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The credit status.</returns>
    [HttpGet("customers/{customerId:guid}/credit", Name = "invoicing.receivables.customers.credit")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<CustomerCreditStatusDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Status(Guid customerId, CancellationToken cancellationToken)
    {
        var status = await mediator.Send(new GetReceivablesCreditStatusQuery(customerId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.retrieved", "Receivables data retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(status, message));
    }

    /// <summary>
    /// Lists the credit limits of a customer over time, the ones starting latest first.
    /// </summary>
    /// <param name="customerId">The customer identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The limit history.</returns>
    [HttpGet("customers/{customerId:guid}/credit-limits", Name = "invoicing.receivables.customers.credit-limits")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CreditLimitDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Limits(Guid customerId, CancellationToken cancellationToken)
    {
        var limits = await mediator.Send(new ListCustomerCreditLimitsQuery(customerId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.listed", "Receivables retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(limits, message));
    }

    /// <summary>
    /// Creates a credit limit with its validity, insurance and reaction policy; the open-ended limit it replaces stops the day
    /// before. Only a credit manager can (403 otherwise). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The limit fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created limit.</returns>
    [HttpPost("credit-limits", Name = "invoicing.receivables.credit-limits.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CreditLimitDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreLimit([FromBody] JsonElement body, [FromServices] IValidator<SaveCreditLimitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditLimitPayload.Parse(body).EnsureTypesAsync(id: null, validator, cancellationToken).ConfigureAwait(false);
        var limit = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.created", "Receivable record created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(limit, message));
    }

    /// <summary>
    /// Updates a credit limit; only a credit manager can (403 otherwise).
    /// </summary>
    /// <param name="id">The limit identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated limit.</returns>
    [HttpPut("credit-limits/{id:guid}", Name = "invoicing.receivables.credit-limits.update")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CreditLimitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateLimit(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveCreditLimitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditLimitPayload.Parse(body).EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var limit = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.updated", "Receivable record updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(limit, message));
    }

    /// <summary>
    /// Deletes a credit limit; only a credit manager can (403 otherwise).
    /// </summary>
    /// <param name="id">The limit identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("credit-limits/{id:guid}", Name = "invoicing.receivables.credit-limits.destroy")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyLimit(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCreditLimitCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>
    /// Overrides the credit block of a customer for a scope and until a date, audited; only a credit manager can (403 otherwise).
    /// </summary>
    /// <param name="customerId">The customer identifier.</param>
    /// <param name="body">The scope, the reason and the optional expiry.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The granted override.</returns>
    [HttpPost("customers/{customerId:guid}/overrides", Name = "invoicing.receivables.customers.overrides.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CreditOverrideDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GrantOverride(Guid customerId, [FromBody] JsonElement body, [FromServices] IValidator<GrantCreditOverrideCommand> validator, CancellationToken cancellationToken)
    {
        var command = CreditOverridePayload.Parse(body).EnsureTypes(customerId, validator);
        var granted = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.override_granted", "Credit override granted", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(granted, message));
    }

    /// <summary>
    /// Revokes a credit override; only a credit manager can (403 otherwise, 422 for an override already revoked).
    /// </summary>
    /// <param name="id">The override identifier.</param>
    /// <param name="body">The optional revoke reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revoked override.</returns>
    [HttpPost("overrides/{id:guid}/revoke", Name = "invoicing.receivables.overrides.revoke")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CreditOverrideDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RevokeOverride(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RevokeCreditOverrideCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = CreditOverrideRevokePayload.Parse(JsonBody.OrEmpty(body)).EnsureTypes(id, validator);
        var revoked = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.override_revoked", "Credit override revoked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(revoked, message));
    }

    /// <summary>
    /// Gets the composite credit risk of a customer: a score from 0 to 100, its rating and its six factors.
    /// </summary>
    /// <param name="customerId">The customer identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The risk assessment.</returns>
    [HttpGet("customers/{customerId:guid}/risk", Name = "invoicing.receivables.customers.risk")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<CreditRiskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Risk(Guid customerId, CancellationToken cancellationToken)
    {
        var risk = await mediator.Send(new GetCreditRiskQuery(customerId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.retrieved", "Receivables data retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(risk, message));
    }

    /// <summary>
    /// Checks the credit of an operation (an order confirmation or a delivery note issue); nothing is changed.
    /// </summary>
    /// <param name="customerId">The customer, required and existing in the tenant.</param>
    /// <param name="scope">The operation, "order" (default) or "delivery_note".</param>
    /// <param name="amount">The amount the operation adds to the exposure (default zero).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The decision: ok, warning or block.</returns>
    [HttpGet("credit-check", Name = "invoicing.receivables.credit-check")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<CreditDecisionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Check(
        [FromQuery(Name = "customer_id")] string? customerId,
        [FromQuery] string? scope,
        [FromQuery] string? amount,
        CancellationToken cancellationToken)
    {
        var decision = await mediator.Send(new CheckCreditQuery(QueryGuids.Read(customerId), scope, amount), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.credit_checked", "Credit check completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(decision, message));
    }
}
