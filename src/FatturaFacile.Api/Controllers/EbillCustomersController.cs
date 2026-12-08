// <copyright file="EbillCustomersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SwissEbill;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SwissEbill.Customers;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The eBill eligibility of the customers (Laravel "ParticipantController", module "swiss_ebill").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/swiss-ebill/customers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EbillCustomersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "swiss_ebill";

    /// <summary>
    /// Verifies the eBill eligibility of the named customers, or of all of them. The work is done within the request.
    /// </summary>
    /// <param name="body">The customers and the cache bypass; may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202 with the number of named customers.</returns>
    [HttpPost("ebill/bulk-verify", Name = "swiss-ebill.customers.bulk-verify")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillBulkVerifyDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BulkVerify(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<BulkVerifyEbillCustomersCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await EbillBulkVerifyPayload.ReadAsync(JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.bulk_verify_queued", "The eBill status of the customers was verified.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Looks a customer up in the participant directory and records the answer on the contact.
    /// </summary>
    /// <param name="id">The customer.</param>
    /// <param name="forceRefresh">The "force_refresh" flag: any value but empty, "0" and "false" skips the cache.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the customer and the participant.</returns>
    [HttpPost("{id:guid}/ebill/sync", Name = "swiss-ebill.customers.sync")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillCustomerSyncDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Sync(Guid id, [FromQuery(Name = "force_refresh")] string? forceRefresh, CancellationToken cancellationToken)
    {
        var force = !string.IsNullOrEmpty(forceRefresh)
            && !string.Equals(forceRefresh, "0", StringComparison.Ordinal)
            && !string.Equals(forceRefresh, "false", StringComparison.OrdinalIgnoreCase);
        var result = await mediator.Send(new SyncEbillCustomerCommand(id, force), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.customer_synced", "The eBill status of the customer was verified.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Links a customer to a participant of the directory.
    /// </summary>
    /// <param name="id">The customer.</param>
    /// <param name="body">The participant id.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the customer.</returns>
    [HttpPost("{id:guid}/ebill/link", Name = "swiss-ebill.customers.link")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillCustomerLinkDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Link(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<LinkEbillCustomerCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await EbillLinkPayload.ReadAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.customer_linked", "The customer was linked to the eBill participant.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
