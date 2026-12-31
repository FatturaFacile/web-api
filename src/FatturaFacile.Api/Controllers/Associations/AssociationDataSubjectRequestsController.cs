// <copyright file="AssociationDataSubjectRequestsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.DataSubjects;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The requests of data subjects to exercise their rights.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/privacy/requests")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationDataSubjectRequestsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    private static readonly string[] Truthy = ["1", "true", "on", "yes"];

    /// <summary>Lists the requests by deadline (grid protocol).</summary>
    /// <param name="status">Only this status.</param>
    /// <param name="overdue">Only the open requests past their deadline.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("", Name = "associations.privacy.requests.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DataSubjectRequestDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery] string? status, [FromQuery] string? overdue, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDataSubjectRequestsQuery(GridRequestReader.Read(Request.Query), status, Truthy.Contains(overdue, StringComparer.Ordinal)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.data_subject_requests_loaded", "Data subject requests retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Registers a request; it is due one month after receipt.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("", Name = "associations.privacy.requests.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DataSubjectRequestDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] ReceiveDataSubjectRequestPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return StoreCoreAsync(payload, cancellationToken);
    }

    /// <summary>Completes a request; an erasure runs within the limits of the legal retention.</summary>
    /// <param name="id">The request.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/complete", Name = "associations.privacy.requests.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DataSubjectRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Complete(Guid id, [FromBody] DataSubjectOutcomePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return CompleteCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>What an erasure would have to keep because the law obliges to.</summary>
    /// <param name="id">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}/erasure-preview", Name = "associations.privacy.requests.erasure-preview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ErasurePreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ErasurePreview(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PreviewErasureQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.erasure_preview_loaded", "Erasure preview retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The data of the person in structured form, for access and portability.</summary>
    /// <param name="id">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}/export", Name = "associations.privacy.requests.export")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DataSubjectExportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Export(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportDataSubjectDataCommand(id, HttpContext.Connection.RemoteIpAddress?.ToString()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.data_subject_data_exported", "Personal data exported", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Extends the deadline once by two further months, with a reason.</summary>
    /// <param name="id">The request.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/extend", Name = "associations.privacy.requests.extend")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DataSubjectRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Extend(Guid id, [FromBody] DataSubjectExtensionPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return ExtendCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Rejects a request with the reason given to the data subject.</summary>
    /// <param name="id">The request.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/reject", Name = "associations.privacy.requests.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DataSubjectRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Reject(Guid id, [FromBody] DataSubjectOutcomePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return RejectCoreAsync(id, payload, cancellationToken);
    }

    private async Task<IActionResult> StoreCoreAsync(ReceiveDataSubjectRequestPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReceiveDataSubjectRequestCommand(payload.Kind, payload.MemberId, payload.RequesterName, payload.RequesterContact, payload.Details, payload.ReceivedAt), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.data_subject_request_received", "Data subject request registered", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> CompleteCoreAsync(Guid id, DataSubjectOutcomePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CompleteDataSubjectRequestCommand(id, payload.Outcome), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.data_subject_request_completed", "Data subject request completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> ExtendCoreAsync(Guid id, DataSubjectExtensionPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExtendDataSubjectRequestCommand(id, payload.Reason), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.data_subject_request_extended", "Deadline extended", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> RejectCoreAsync(Guid id, DataSubjectOutcomePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RejectDataSubjectRequestCommand(id, payload.Outcome), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.data_subject_request_rejected", "Data subject request rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
