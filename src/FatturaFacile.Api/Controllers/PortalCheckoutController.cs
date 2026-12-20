// <copyright file="PortalCheckoutController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Portal;
using FatturaFacile.Application.Portal;
using FatturaFacile.Application.Portal.Checkout;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Online payment checkout endpoint for customer portal invoices (Laravel "PortalCheckoutController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/portal/invoices/{id:guid}/checkout")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class PortalCheckoutController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Opens or reuses a hosted payment page for the open balance of an invoice.
    /// </summary>
    /// <param name="id">The invoice identifier.</param>
    /// <param name="payload">Optional payment method payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created or reused payment link details.</returns>
    [HttpPost("", Name = "portal.session.invoices.checkout")]
    [ProducesResponseType<ApiResponse<PortalCheckoutDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] StorePortalCheckoutPayload? payload,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new CreatePortalInvoiceCheckoutCommand(
                PortalHttpRequest.BearerToken(Request),
                id,
                payload?.PaymentMethod,
                PortalHttpRequest.IpAddress(HttpContext),
                PortalHttpRequest.UserAgent(Request)),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("portal.messages.checkout_created", "Payment page created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
