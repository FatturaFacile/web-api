// <copyright file="AssociationProtocolController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Associations.Protocol;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The protocol register of the correspondence.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/protocol")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationProtocolController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists the protocol, the latest registration first (grid protocol).</summary>
    /// <param name="year">Only this year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("", Name = "associations.protocol.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ProtocolEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery] int? year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListProtocolEntriesQuery(GridRequestReader.Read(Request.Query), year), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.protocol_entries_loaded", "Protocol retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Registers correspondence with the next number of the year, optionally with its document.</summary>
    /// <param name="direction">Incoming, outgoing or internal.</param>
    /// <param name="registeredOn">The day of registration.</param>
    /// <param name="documentDate">The date of the document.</param>
    /// <param name="correspondent">The sender or recipient.</param>
    /// <param name="subject">The subject.</param>
    /// <param name="category">The category.</param>
    /// <param name="meetingId">The related meeting.</param>
    /// <param name="file">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("", Name = "associations.protocol.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The form fields.")]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    [ProducesResponseType<ApiResponse<ProtocolEntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromForm] string? direction, [FromForm(Name = "registered_on")] string? registeredOn, [FromForm(Name = "document_date")] string? documentDate, [FromForm] string? correspondent, [FromForm] string? subject, [FromForm] string? category, [FromForm(Name = "meeting_id")] string? meetingId, IFormFile? file, CancellationToken cancellationToken)
    {
        ReadOnlyMemory<byte>? content = null;
        if (file is not null)
        {
            var buffer = new MemoryStream();
            await using (buffer.ConfigureAwait(false))
            {
                await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
                content = buffer.ToArray();
            }
        }

        var result = await mediator.Send(new RegisterProtocolEntryCommand(direction, registeredOn, documentDate, correspondent, subject, category, meetingId, file?.FileName, file?.ContentType, content), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.protocol_entry_registered", "Protocol entry registered", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Cancels an entry with a reason; the number stays used.</summary>
    /// <param name="id">The entry.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/cancel", Name = "associations.protocol.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ProtocolEntryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Cancel(Guid id, [FromBody] CancelProtocolEntryPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return CancelCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Downloads the document of an entry.</summary>
    /// <param name="id">The entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/download", Name = "associations.protocol.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DownloadProtocolDocumentQuery(id), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    private async Task<IActionResult> CancelCoreAsync(Guid id, CancelProtocolEntryPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelProtocolEntryCommand(id, payload.Reason), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.protocol_entry_cancelled", "Protocol entry cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
