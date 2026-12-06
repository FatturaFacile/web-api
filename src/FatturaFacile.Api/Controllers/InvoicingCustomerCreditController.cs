// <copyright file="InvoicingCustomerCreditController.cs" company="Fattura Facile">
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
/// The credit profile of a customer of the invoicing module (Laravel "CustomerCreditController"): the evaluated profile, the
/// credit limit of the profile and the release of the credit holds of the sales orders.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing/customer-credit")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class InvoicingCustomerCreditController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Evaluates the credit profile of a customer against its open receivables and committed orders (404 for a customer
    /// that does not exist in the tenant).
    /// </summary>
    /// <param name="customerId">The customer identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The credit profile.</returns>
    [HttpGet("{customerId:guid}", Name = "invoicing.customer-credit.show")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<CustomerCreditProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid customerId, CancellationToken cancellationToken)
    {
        var profile = await mediator.Send(new GetCustomerCreditQuery(customerId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.retrieved", "Receivables data retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(profile, message));
    }

    /// <summary>
    /// Sets the credit limit of the profile of a customer, which is evaluated again; only a credit manager can (403 otherwise).
    /// </summary>
    /// <param name="body">The customer and its new limit.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evaluated credit profile.</returns>
    [HttpPost("limit", Name = "invoicing.customer-credit.limit")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomerCreditProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateLimit([FromBody] JsonElement body, [FromServices] IValidator<UpdateCustomerCreditLimitCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CreditCustomerLimitPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var profile = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.limit_updated", "Credit limit updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(profile, message));
    }

    /// <summary>
    /// Releases an active credit hold of a sales order; only a credit manager can (403 otherwise, 404 for an unknown hold,
    /// 422 for a hold that is not active).
    /// </summary>
    /// <param name="holdId">The hold identifier.</param>
    /// <param name="body">The optional release notes.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The released hold.</returns>
    [HttpPost("holds/{holdId:guid}/release", Name = "invoicing.customer-credit.holds.release")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<HoldReleaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReleaseHold(
        Guid holdId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ReleaseCustomerHoldCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = CreditHoldReleasePayload.Parse(JsonBody.OrEmpty(body)).EnsureTypes(holdId, validator);
        var released = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("receivables.messages.hold_released", "Hold released successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(released, message));
    }
}
