// <copyright file="AssociationMeetingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Associations.Ballots;
using FatturaFacile.Application.Associations.Meetings;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The meetings of the assembly, of the board and of the other bodies.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/meetings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationMeetingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists the meetings.</summary>
    /// <param name="body">Only this body.</param>
    /// <param name="status">Only this status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet(Name = "associations.meetings.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MeetingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery] string? body, [FromQuery] string? status, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMeetingsQuery(GridRequestReader.Read(Request.Query), body, status), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.meetings_loaded", "Meetings retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Prepares a meeting.</summary>
    /// <param name="payload">The meeting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost(Name = "associations.meetings.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MeetingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] MeetingFields payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return StoreCoreAsync(payload, cancellationToken);
    }

    /// <summary>Shows a meeting with agenda, attachments, participants and quorum.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}", Name = "associations.meetings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MeetingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMeetingQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.meeting_loaded", "Meeting retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Updates a meeting that is not held yet.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="payload">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("{id:guid}", Name = "associations.meetings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MeetingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update(Guid id, [FromBody] MeetingFields payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return UpdateCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Deletes a draft meeting.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "associations.meetings.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteMeetingCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Adds a point to the agenda.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="payload">The point.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/agenda-items", Name = "associations.meetings.agenda-items.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AgendaItemDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> AgendaItemsStore(Guid id, [FromBody] AgendaItemPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return AgendaItemsStoreCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Attaches a document to the notice.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="file">The file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/attachments", Name = "associations.meetings.attachments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    [ProducesResponseType<ApiResponse<MeetingAttachmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AttachmentsStore(Guid id, IFormFile? file, CancellationToken cancellationToken)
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

        var result = await mediator.Send(new AddMeetingAttachmentCommand(id, file?.FileName, file?.ContentType, content), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.attachment_added", "Document attached", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Records who is present and who is absent.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="payload">The attendance.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/attendance", Name = "associations.meetings.attendance")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MeetingQuorumDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Attendance(Guid id, [FromBody] MeetingAttendancePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return AttendanceCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Prepares a ballot.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="payload">The ballot.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/ballots", Name = "associations.meetings.ballots.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BallotDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> BallotsStore(Guid id, [FromBody] CreateBallotPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return BallotsStoreCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Cancels a meeting that has not been held.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/cancel", Name = "associations.meetings.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MeetingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelMeetingCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.meeting_cancelled", "Meeting cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Closes a held meeting.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/close", Name = "associations.meetings.close")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MeetingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Close(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CloseMeetingCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.meeting_closed", "Meeting closed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the deliveries of the notice.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}/deliveries", Name = "associations.meetings.deliveries")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MeetingDeliveryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Deliveries(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMeetingDeliveriesQuery(id, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.deliveries_loaded", "Deliveries retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Opens a convened meeting; refused without the quorum.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="payload">The call.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/hold", Name = "associations.meetings.hold")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MeetingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Hold(Guid id, [FromBody] HoldMeetingPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return HoldCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Prints the letters of the notice and records them as delivered.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="participantIds">Comma separated participants, everybody when empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("{id:guid}/letter", Name = "associations.meetings.letter")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Letter(Guid id, [FromQuery(Name = "participant_ids")] string? participantIds, CancellationToken cancellationToken)
    {
        List<Guid> wanted = [];
        foreach (var part in (participantIds ?? string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            // An unknown value selects nobody instead of everybody.
            wanted.Add(Guid.TryParse(part, out var participant) ? participant : Guid.Empty);
        }

        var result = await mediator.Send(new PrintMeetingLettersCommand(id, wanted), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>Generates the draft minutes of a held meeting.</summary>
    /// <param name="id">The meeting.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/minutes", Name = "associations.meetings.minutes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MinutesDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> MinutesStore(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateMeetingMinutesCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.minutes_created", "Minutes drafted", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> StoreCoreAsync(MeetingFields payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveMeetingCommand(Id: null, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.meeting_created", "Meeting prepared", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> UpdateCoreAsync(Guid id, MeetingFields payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveMeetingCommand(id, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.meeting_updated", "Meeting updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> AgendaItemsStoreCoreAsync(Guid id, AgendaItemPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AddAgendaItemCommand(id, payload.Title, payload.Description), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.agenda_item_added", "Point added to the agenda", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> AttendanceCoreAsync(Guid id, MeetingAttendancePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecordMeetingAttendanceCommand(id, payload.Entries), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.attendance_recorded", "Attendance recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> BallotsStoreCoreAsync(Guid id, CreateBallotPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateBallotCommand(id, payload.Question, payload.Options, payload.IsSecret, payload.MajorityRule, payload.QualifiedPercent, payload.AgendaItemId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.ballot_created", "Ballot prepared", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> HoldCoreAsync(Guid id, HoldMeetingPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new HoldMeetingCommand(id, payload.Call), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.meeting_held", "Meeting opened", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
