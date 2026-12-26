// <copyright file="WorkflowRemoteApprovalController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Api.Workflows;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Workflows.Remote;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The single-use approval links: public, without a tenant header, throttled. The secret of the link is the credential. A
/// link never decides by itself: it is read first and the decision is taken only on an explicit confirmation.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(WorkflowRoutes.RemoteApproval)]
[Produces("application/json")]
[AllowAnonymous]
[EnableRateLimiting(RateLimitingSettings.WorkflowRemoteApprovalPolicy)]
public sealed class WorkflowRemoteApprovalController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Takes the decision with the secret in the body.</summary>
    /// <param name="body">The "token", "action", "confirm" and, for large amounts, "password" or "otp".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "workflows.remote-approval")]
    [ProducesResponseType<ApiResponse<WorkflowRemoteDecisionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Consume(
        [FromBody] JsonElement body,
        [FromServices] IValidator<ConfirmWorkflowRemoteApprovalCommand> validator,
        CancellationToken cancellationToken) =>
        DecideAsync(token: null, body, validator, cancellationToken);

    /// <summary>What the confirmation page shows; nothing is consumed.</summary>
    /// <param name="token">The secret of the link.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{token}", Name = "workflows.remote-approval.show")]
    [ProducesResponseType<ApiResponse<WorkflowRemoteApprovalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    public async Task<IActionResult> Show(string token, CancellationToken cancellationToken)
    {
        var action = new QueryReader(Request.Query).ReadText("action");
        var result = await mediator.Send(new GetWorkflowRemoteApprovalQuery(token, action), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("remoteTokenRead", "Remote approval token read", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Takes the decision after the approver confirmed it.</summary>
    /// <param name="token">The secret of the link.</param>
    /// <param name="body">The "action", "confirm", "comment" and, for large amounts, "password" or "otp".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{token}/confirm", Name = "workflows.remote-approval.confirm")]
    [ProducesResponseType<ApiResponse<WorkflowRemoteDecisionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status410Gone)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> Confirm(
        string token,
        [FromBody] JsonElement body,
        [FromServices] IValidator<ConfirmWorkflowRemoteApprovalCommand> validator,
        CancellationToken cancellationToken) =>
        DecideAsync(token, body, validator, cancellationToken);

    private async Task<IActionResult> DecideAsync(
        string? token,
        JsonElement body,
        IValidator<ConfirmWorkflowRemoteApprovalCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowCalendarPayload.ReadConfirmationAsync(token, body, Request, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("remoteDecisionRecorded", "Decision recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(WorkflowRoutes.Messages + key, fallback, cancellationToken);
}
