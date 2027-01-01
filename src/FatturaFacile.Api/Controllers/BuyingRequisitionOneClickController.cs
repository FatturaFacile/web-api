// <copyright file="BuyingRequisitionOneClickController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Buying;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The one-click approval link of the notification emails (Laravel "PurchaseRequisitionController@oneClickAction"): it is
/// reached from a mail client, so it has no session and no tenant header; the signed token names the tenant, the requisition
/// and the approver. It is throttled like the other public routes.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/procurement/purchase-requisitions/one-click-action")]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.AuthPolicy)]
public sealed class BuyingRequisitionOneClickController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Applies the decision of a signed token as the approver it names. A malformed, expired or used token is refused with
    /// 422 on the field "token", a token of the other action on the field "action".
    /// </summary>
    /// <param name="body">The "token", the "action" (approve or reject) and the "comment" (required to reject).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requisition.</returns>
    [HttpPost("", Name = "procurement.purchase-requisitions.one-click-action")]
    [ProducesResponseType<ApiResponse<RequisitionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Apply([FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var command = new OneClickRequisitionActionCommand(RequisitionHttp.ReadString(body, "token"), RequisitionHttp.ReadString(body, "action"), RequisitionHttp.ReadString(body, "comment"), RequisitionHttp.Address(HttpContext), RequisitionHttp.Agent(HttpContext));
        var requisition = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var approved = string.Equals(command.Action, "approve", StringComparison.Ordinal);
        var message = approved
            ? await messages.TranslateAsync("buying.messages.requisition_approved", "Purchase requisition approved", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("buying.messages.requisition_rejected", "Purchase requisition rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(requisition, message));
    }
}
