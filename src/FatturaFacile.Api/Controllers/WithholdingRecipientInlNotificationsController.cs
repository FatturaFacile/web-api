// <copyright file="WithholdingRecipientInlNotificationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.WithholdingRecipients;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.WithholdingRecipients;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The preventive INL communications of occasional workers (module "withholding_recipients").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated confirmation messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/withholding-recipients")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WithholdingRecipientInlNotificationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "withholding_recipients";
    private const string CsrfCategory = "Security";
    private const string CsrfRule = "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)";
    private const string CsrfJustification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.";

    /// <summary>Lists the communications of a recipient.</summary>
    /// <param name="id">The recipient.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communications.</returns>
    [HttpGet("recipients/{id:guid}/inl-notifications", Name = "withholding-recipients.inl.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RecipientInlNotificationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListInlNotificationsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Prepares a communication as a draft. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The recipient.</param>
    /// <param name="body">The work period and activity.</param>
    /// <param name="validator">The validator of the command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communication in its new state.</returns>
    [HttpPost("recipients/{id:guid}/inl-notifications", Name = "withholding-recipients.inl.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecipientInlNotificationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfJustification)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<GenerateInlNotificationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WithholdingRecipientPayload.InlAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("inlGenerated", "INL communication generated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Records that a communication was sent.</summary>
    /// <param name="id">The communication.</param>
    /// <param name="body">The optional protocol reference and sending time.</param>
    /// <param name="validator">The validator of the command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communication in its new state.</returns>
    [HttpPost("inl-notifications/{id:guid}/mark-sent", Name = "withholding-recipients.inl.mark-sent")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecipientInlNotificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfJustification)]
    public async Task<IActionResult> MarkSent(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<MarkInlNotificationSentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WithholdingRecipientPayload.MarkSentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("inlSent", "INL communication marked as sent.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Cancels a communication.</summary>
    /// <param name="id">The communication.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The communication in its new state.</returns>
    [HttpPost("inl-notifications/{id:guid}/cancel", Name = "withholding-recipients.inl.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecipientInlNotificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfJustification)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelInlNotificationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("inlCancelled", "INL communication cancelled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads a communication as PDF, XML or JSON.</summary>
    /// <param name="id">The communication.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("inl-notifications/{id:guid}/download", Name = "withholding-recipients.inl.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var format = new QueryReader(Request.Query).ReadText("format");
        var file = await mediator.Send(new DownloadInlNotificationQuery(id, format), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("withholdingRecipients.message." + key, fallback, cancellationToken);
}
