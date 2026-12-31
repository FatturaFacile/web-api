// <copyright file="CertifiedMailMessageActionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CertifiedMail;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Net.Http.Headers;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// What is done with a certified message: assignment, linking, triage, reply, preservation and downloads.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/certified-mail/messages/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CertifiedMailMessageActionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "certified_mail";

    /// <summary>Assigns a message to a person or a role.</summary>
    /// <param name="id">The message.</param>
    /// <param name="body">user_id and/or role.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("assign", Name = "certified-mail.messages.assign")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MessageDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Assign(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<AssignMessageCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CertifiedMailPayload.AssignAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await DoneAsync(result, "certifiedMail.server.messageAssigned", "The message was assigned.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Links a message to a record of the company, or removes the link.</summary>
    /// <param name="id">The message.</param>
    /// <param name="body">entity_type and entity_id.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("link-entity", Name = "certified-mail.messages.link")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MessageDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LinkEntity(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<LinkEntityCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CertifiedMailPayload.LinkAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await DoneAsync(result, "certifiedMail.server.messageLinked", "The link was saved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sets the triage status of a message.</summary>
    /// <param name="id">The message.</param>
    /// <param name="body">triage_status.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("triage", Name = "certified-mail.messages.triage")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MessageDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Triage(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<TriageMessageCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await CertifiedMailPayload.TriageAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await DoneAsync(result, "certifiedMail.server.messageTriaged", "The status was saved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sends a certified reply; the body is JSON, or a multipart form with the attachments.</summary>
    /// <param name="id">The message answered.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sent message.</returns>
    [HttpPost("reply", Name = "certified-mail.messages.reply")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [RequestSizeLimit(CertifiedMailReplyReader.MaxBytes)]
    [RequestFormLimits(MultipartBodyLengthLimit = CertifiedMailReplyReader.MaxBytes)]
    [ProducesResponseType<ApiResponse<MessageDetailDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reply(Guid id, [FromServices] IValidator<ReplyMessageCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CertifiedMailReplyReader.ReadAsync(id, Request, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("certifiedMail.server.replySent", "The certified reply was sent.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Hands the envelope of a message over to the digital preservation.</summary>
    /// <param name="id">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("preserve", Name = "certified-mail.messages.preserve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MessageDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preserve(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PreserveMessageCommand(id), cancellationToken).ConfigureAwait(false);
        return await DoneAsync(result, "certifiedMail.server.messagePreserved", "The envelope was handed over to the digital preservation.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads a file of the envelope.</summary>
    /// <param name="id">The message.</param>
    /// <param name="kind">eml, postacert, daticert or signature.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("download/{kind}", Name = "certified-mail.messages.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, string kind, CancellationToken cancellationToken) =>
        Download(await mediator.Send(new DownloadEnvelopeQuery(id, kind), cancellationToken).ConfigureAwait(false));

    /// <summary>Downloads an attachment.</summary>
    /// <param name="id">The message.</param>
    /// <param name="attachmentId">The attachment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("attachments/{attachmentId:guid}/download", Name = "certified-mail.attachments.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Attachment(Guid id, Guid attachmentId, CancellationToken cancellationToken) =>
        Download(await mediator.Send(new DownloadAttachmentQuery(id, attachmentId), cancellationToken).ConfigureAwait(false));

    private FileContentResult Download(CertifiedMailFile file)
    {
        // The media type of a received attachment is not trusted.
        Response.Headers.XContentTypeOptions = "nosniff";
        var type = MediaTypeHeaderValue.TryParse(file.ContentType, out _) ? file.ContentType : "application/octet-stream";
        return File(file.Content.ToArray(), type, file.FileName);
    }

    private async Task<IActionResult> DoneAsync(MessageDetailDto result, string key, string fallback, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(result, await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false)));
}
