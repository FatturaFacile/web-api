// <copyright file="PortalSubscriptionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Application.SubscriptionBilling.Portal;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The subscriptions of a customer through the magic link of the customer portal (Laravel "PortalSubscriptionController"): there is no
/// session, the secret token of the link is the credential and identifies the customer and the company. Read only; rate limited per
/// client address.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/portal/subscriptions")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.QuoteSignaturePolicy)]
public sealed class PortalSubscriptionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the subscriptions of the customer of the link, with their plan, status, next billing day, term and issued invoices. A link that
    /// is unknown, expired or of another area answers 404; a link limited to a record answers 403.
    /// </summary>
    /// <param name="token">The token of the link.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The subscriptions.</returns>
    [HttpGet("{token}", Name = "portal.subscriptions.list")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PortalSubscriptionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Index(string token, CancellationToken cancellationToken)
    {
        var subscriptions = await mediator.Send(new GetPortalSubscriptionsQuery(token), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("subscription_billing.messages.portal_subscriptions_retrieved", "Subscriptions", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(subscriptions, message));
    }
}
