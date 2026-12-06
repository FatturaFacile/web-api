// <copyright file="PrivacyDataSubjectRequestsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Privacy.Compliance.Requests;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The data subject requests (Laravel "PrivacyComplianceController" and "PrivacyOperationsController", module "system"):
/// registration, identity check, work, completion or rejection, deadline extension, export and erasure.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/privacy/data-subject-requests")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrivacyDataSubjectRequestsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the privacy endpoints (owners and administrators).
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// Lists the requests, newest first.
    /// </summary>
    /// <param name="status">Only the requests in this status.</param>
    /// <param name="overdue">"1" or "true" for the open requests past their deadline.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requests.</returns>
    [HttpGet("", Name = "settings.privacy.dsr.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PrivacyDataSubjectRequestDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] string? status, [FromQuery] string? overdue, CancellationToken cancellationToken)
    {
        var requests = await mediator.Send(new ListPrivacyRequestsQuery(status, QueryFlags.Parse(overdue) == true), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(requests, await messages.TranslateAsync("privacy.messages.retrieved", "Data retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Registers a request. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpPost("", Name = "settings.privacy.dsr.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyDataSubjectRequestDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RegisterPrivacyRequestCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RegisterPrivacyRequestCommand(
            reader.ReadString(body, "request_type").Value,
            reader.ReadString(body, "regulation").Value,
            reader.ReadString(body, "subject_type").Value,
            reader.ReadGuid(body, "subject_id").Value,
            reader.ReadString(body, "requester_reference").Value,
            reader.ReadString(body, "notes").Value);
        var created = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(created, await messages.TranslateAsync("privacy.messages.dsr_registered", "Data subject request registered", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Gets a request with its history.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpGet("{id:guid}", Name = "settings.privacy.dsr.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PrivacyDataSubjectRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var found = await mediator.Send(new GetPrivacyRequestQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(found, await messages.TranslateAsync("privacy.messages.retrieved", "Data retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Verifies the identity of the requester (status "received" only).
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="body">The method and the note.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpPost("{id:guid}/verify-identity", Name = "settings.privacy.dsr.verify-identity")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyDataSubjectRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> VerifyIdentity(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body,
        [FromServices] IValidator<VerifyPrivacyRequestIdentityCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new VerifyPrivacyRequestIdentityCommand(id, reader.ReadString(body, "method").Value, reader.ReadString(body, "note").Value);
        var updated = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(updated, await messages.TranslateAsync("privacy.messages.identity_verified", "Identity verified", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Starts the work on a request whose identity was verified.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpPost("{id:guid}/start", Name = "settings.privacy.dsr.start")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyDataSubjectRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Start(Guid id, CancellationToken cancellationToken)
    {
        var updated = await mediator.Send(new StartPrivacyRequestCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(updated, await messages.TranslateAsync("privacy.messages.dsr_started", "Request started", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Completes a request in progress.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="body">The written response (optional for some types).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpPost("{id:guid}/complete", Name = "settings.privacy.dsr.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyDataSubjectRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Complete(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body,
        [FromServices] IValidator<CompletePrivacyRequestCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CompletePrivacyRequestCommand(id, reader.ReadString(body, "response_summary").Value);
        var updated = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(updated, await messages.TranslateAsync("privacy.messages.dsr_completed", "Request completed", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Rejects a request that is not closed yet.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="body">The reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpPost("{id:guid}/reject", Name = "settings.privacy.dsr.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyDataSubjectRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body,
        [FromServices] IValidator<RejectPrivacyRequestCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectPrivacyRequestCommand(id, reader.ReadString(body, "reason").Value);
        var updated = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(updated, await messages.TranslateAsync("privacy.messages.dsr_rejected", "Request rejected", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Extends the deadline of a request, once.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="body">The days and the reason.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpPost("{id:guid}/extend", Name = "settings.privacy.dsr.extend")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyDataSubjectRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Extend(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement body,
        [FromServices] IValidator<ExtendPrivacyRequestCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExtendPrivacyRequestCommand(id, reader.ReadInt(body, "days").Value, reader.ReadString(body, "reason").Value);
        var updated = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(updated, await messages.TranslateAsync("privacy.messages.deadline_extended", "Deadline extended", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Downloads the zip export (JSON and CSV) of an access or portability request in progress; the export is logged.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The zip archive.</returns>
    [HttpGet("{id:guid}/export", Name = "settings.privacy.dsr.export")]
    [ModuleAccess(Module)]
    [Produces("application/zip")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportPrivacyRequestCommand(id, HttpContext.Connection.RemoteIpAddress?.ToString()), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>
    /// Executes the erasure of the subject of an erasure request; the call is logged and irreversible.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request, ended as completed or as partially completed under a legal hold.</returns>
    [HttpPost("{id:guid}/execute-erasure", Name = "settings.privacy.dsr.execute-erasure")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PrivacyDataSubjectRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExecuteErasure(Guid id, CancellationToken cancellationToken)
    {
        var updated = await mediator.Send(new ExecutePrivacyErasureCommand(id, HttpContext.Connection.RemoteIpAddress?.ToString()), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(updated, await messages.TranslateAsync("privacy.messages.erasure_executed", "Erasure / restriction executed with statutory retention verification", cancellationToken).ConfigureAwait(false)));
    }
}
