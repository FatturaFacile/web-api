// <copyright file="EbillHubRecipientsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PagoPaEbillHub;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PagoPaEbillHub;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>What the eBill networks say about the customers of a biller (Laravel "EbillRecipientController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal/ebill/recipients")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EbillHubRecipientsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = EbillHubBillersController.Module;

    /// <summary>Lists the subscriptions, newest first; filter[customer_id][], filter[biller_profile_id][] and filter[subscription_status][] narrow the list.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "ebill-hub.recipients.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EbillSubscriptionDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEbillRecipientsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "ebill_hub.message.recipients_listed", "eBill recipients retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows the latest subscription of a customer, whatever the biller.</summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("by-customer/{customerId:guid}", Name = "ebill-hub.recipients.by-customer")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EbillSubscriptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ByCustomer(Guid customerId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEbillRecipientByCustomerQuery(customerId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.recipient_loaded", "eBill recipient retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Asks the network whether a customer receives the eBills of a biller: biller_profile_id is required, and so is one of customer_id,
    /// email, uid or ebill_account_id; force_refresh asks the network again even when a recent answer is stored.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("lookup", Name = "ebill-hub.recipients.lookup")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillSubscriptionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Lookup([FromBody] JsonElement body, [FromServices] IValidator<LookupEbillRecipientCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EbillHubPayload.LookupAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ebill_hub.message.recipient_looked_up", "eBill recipient looked up.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
