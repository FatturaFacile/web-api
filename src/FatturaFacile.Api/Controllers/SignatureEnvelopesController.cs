// <copyright file="SignatureEnvelopesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ElectronicSignature;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The signature center of the company: envelopes sent for signature and their follow-up, module "electronic_signature".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/signatures")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SignatureEnvelopesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "electronic_signature";

    /// <summary>Reads the cards of the signature center: envelopes out for signature, completed this month, expiring soon, declined or expired.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dashboard", Name = "signatures.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SignatureDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSignatureDashboardQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>Lists the signature envelopes of the company, latest first, with their recipients.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("envelopes", Name = "signatures.envelopes.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SignatureEnvelopeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListSignatureEnvelopesQuery(
            GridRequestReader.Read(Request.Query),
            query.ReadText("status"),
            query.ReadText("level"),
            query.ReadText("jurisdiction"),
            query.ReadText("provider"),
            query.ReadText("signable_type"),
            query.ReadGuid("signable_id"),
            query.ReadText("search"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("signatures.message.listed", "Signature envelopes loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates a draft envelope for a document and, with "send", sends it at once. The body is JSON or a multipart form with the
    /// "file" of an upload. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("envelopes", Name = "signatures.envelopes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("application/json", "multipart/form-data")]
    [ProducesResponseType<ApiResponse<SignatureEnvelopeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromServices] IValidator<CreateSignatureEnvelopeCommand> validator, CancellationToken cancellationToken)
    {
        var body = await SignatureRequestBody.ReadAsync(Request, cancellationToken).ConfigureAwait(false);
        var command = await SignaturePayload.CreateAsync(body.Fields, body.File, Ip(), UserAgent(), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = command.Send
            ? await messages.TranslateAsync("signatures.message.sent", "The envelope has been sent.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("signatures.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a signature envelope with its recipients.</summary>
    /// <param name="id">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("envelopes/{id:guid}", Name = "signatures.envelopes.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SignatureEnvelopeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSignatureEnvelopeQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result));
    }

    /// <summary>Reads the audit trail of an envelope; the "chain_valid" meta tells whether its hash chain is intact.</summary>
    /// <param name="id">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("envelopes/{id:guid}/audit", Name = "signatures.envelopes.audit")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SignatureAuditEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Audit(Guid id, CancellationToken cancellationToken)
    {
        var trail = await mediator.Send(new GetSignatureAuditQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.listed", "Signature envelopes loaded.", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["chain_valid"] = trail.ChainValid };
        return Ok(ApiResponse.Success(trail.Entries, message, meta));
    }

    /// <summary>Downloads the original document, the signed document or the certificate of completion; the download is audited.</summary>
    /// <param name="id">The envelope.</param>
    /// <param name="kind">What to download: original, signed or certificate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("envelopes/{id:guid}/download/{kind}", Name = "signatures.envelopes.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, string kind, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadSignatureDocumentCommand(id, kind, Ip(), UserAgent()), cancellationToken).ConfigureAwait(false);
        return SignatureDownload.Inline(this, file);
    }

    /// <summary>Records a signature written on a tablet in presence of an operator and signs for the recipient.</summary>
    /// <param name="id">The envelope.</param>
    /// <param name="recipientId">The recipient who writes.</param>
    /// <param name="body">The pen vectors, the writing area, the consents and the identity data.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("envelopes/{id:guid}/recipients/{recipientId:guid}/graphometric", Name = "signatures.envelopes.graphometric")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SignatureSignResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Graphometric(Guid id, Guid recipientId, [FromBody] JsonElement body, [FromServices] IValidator<RecordGraphometricSignatureCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SignaturePayload.GraphometricAsync(id, recipientId, body, Ip(), UserAgent(), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.graphometricRecorded", "The graphometric signature has been recorded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sends the signing link again to the recipients whose turn it is.</summary>
    /// <param name="id">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("envelopes/{id:guid}/remind", Name = "signatures.envelopes.remind")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SignatureReminderDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Remind(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RemindSignatureEnvelopeCommand(id, Ip(), UserAgent()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.reminded", "The reminder has been sent.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sends a draft envelope to its recipients.</summary>
    /// <param name="id">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("envelopes/{id:guid}/send", Name = "signatures.envelopes.send")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SignatureEnvelopeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Send(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SendSignatureEnvelopeCommand(id, Ip(), UserAgent()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.sent", "The envelope has been sent.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Voids an envelope that has not been completed: the signing links stop working and the recipients who were asked are told.</summary>
    /// <param name="id">The envelope.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("envelopes/{id:guid}/void", Name = "signatures.envelopes.void")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SignatureEnvelopeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> VoidEnvelope(Guid id, [FromServices] IValidator<VoidSignatureEnvelopeCommand> validator, CancellationToken cancellationToken)
    {
        var body = await SignatureRequestBody.ReadAsync(Request, cancellationToken).ConfigureAwait(false);
        var command = await SignatureConfigPayload.VoidAsync(id, body.Fields, Ip(), UserAgent(), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("signatures.message.voided", "The envelope has been voided.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Renders a business document the way it would be sent for signature, so that it can be read first. The sender needs the right to send.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("preview", Name = "signatures.preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new PreviewSignableDocumentQuery(query.ReadText("signable_type"), query.ReadGuid("signable_id"), query.ReadText("locale"));
        var file = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return SignatureDownload.Inline(this, file);
    }

    private string? Ip() => HttpContext.Connection.RemoteIpAddress?.ToString();

    private string? UserAgent() => Request.Headers.UserAgent.ToString() is { Length: > 0 } agent ? agent : null;
}
