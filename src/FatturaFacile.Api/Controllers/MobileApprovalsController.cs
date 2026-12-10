// <copyright file="MobileApprovalsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Mobile;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Mobile.Approvals;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The approval inbox and the quick decisions of the mobile app (push banner, swipe).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/mobile/approvals")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MobileApprovalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The manager inbox: the pending steps assigned to the user or to one of their roles, ordered by due date. Page with "page" and
    /// "per_page" (25 by default, 200 at most).
    /// </summary>
    /// <param name="pageNumber">The page, from 1.</param>
    /// <param name="pageSize">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The steps of the page, with "current_page", "last_page" and "total" in the meta.</returns>
    [HttpGet(Name = "mobile.approvals.inbox")]
    [ModuleAccess(MobileModule.Name)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MobileApprovalStepDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Inbox([FromQuery(Name = "page")] string? pageNumber, [FromQuery(Name = "per_page")] string? pageSize, CancellationToken cancellationToken)
    {
        var current = Number(pageNumber, 1);
        var perPage = Number(pageSize, 25);
        var page = await mediator.Send(new ListApprovalsQuery(current, perPage), cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["current_page"] = current,
            ["last_page"] = Math.Max(1, (int)Math.Ceiling(page.Total / (double)perPage)),
            ["total"] = page.Total,
        };
        var message = await messages.TranslateAsync("mobile.messages.approvals_pending", "Pending approvals", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<IReadOnlyList<MobileApprovalStepDto>>(page.Items, message, meta));
    }

    /// <summary>
    /// Approves or rejects a pending step. It needs a registered device (428 otherwise); an "Idempotency-Key" header, or the
    /// "idempotency_key" field, makes retries safe.
    /// </summary>
    /// <param name="stepId">The step.</param>
    /// <param name="body">The "decision" ("approved" or "rejected"), the "comment" and the "idempotency_key".</param>
    /// <param name="idempotencyKey">The "Idempotency-Key" header, used when the body carries no key.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The step and its status.</returns>
    [HttpPost("{stepId:guid}/decision", Name = "mobile.approvals.decide")]
    [ModuleAccess(MobileModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MobileApprovalOutcome>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status428PreconditionRequired)]
    public async Task<IActionResult> Decide(
        Guid stepId,
        [FromBody] JsonElement body,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        [FromServices] IValidator<DecideApprovalCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await MobilePayload.DecideAsync(stepId, body, idempotencyKey, validator, cancellationToken).ConfigureAwait(false);
        var outcome = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("mobile.messages.decision_recorded", "Decision recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(outcome, message));
    }

    private static int Number(string? text, int fallback) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : fallback;
}
