// <copyright file="AssociationMemberAreaController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>
/// Self-service member, guardian, and instructor endpoints under /api/v1/association-area.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/association-area")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class AssociationMemberAreaController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Creates an online payment link for a fee instalment.
    /// </summary>
    /// <param name="id">The instalment identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created payment link details.</returns>
    [HttpPost("instalments/{id:guid}/pay", Name = "associations.area.instalments.pay")]
    [ProducesResponseType<ApiResponse<PayInstalmentResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> PayInstalment(
        Guid id,
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PayInstalmentCommand(areaToken, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.payment_link_created", "Payment link created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Lists courses taught by the authenticated instructor.
    /// </summary>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The instructor's courses.</returns>
    [HttpGet("instructor/courses", Name = "associations.area.instructor.courses")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InstructorCourseDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> InstructorCourses(
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListInstructorCoursesQuery(areaToken), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.courses_loaded", "Courses retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Records attendance for a lesson day of a course taught by the authenticated instructor.
    /// </summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="payload">The attendance entries.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recorded attendance entries.</returns>
    [HttpPost("instructor/courses/{id:guid}/attendance", Name = "associations.area.instructor.attendance")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AttendanceEntryResultDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> RecordInstructorAttendance(
        Guid id,
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        [FromBody] RecordInstructorAttendancePayload payload,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return RecordInstructorAttendanceCoreAsync(id, areaToken, payload, cancellationToken);
    }

    /// <summary>
    /// Lists enrolled participants of a course taught by the authenticated instructor.
    /// </summary>
    /// <param name="id">The course identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The enrolled participants.</returns>
    [HttpGet("instructor/courses/{id:guid}/participants", Name = "associations.area.instructor.participants")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InstructorParticipantDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> InstructorParticipants(
        Guid id,
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListInstructorParticipantsQuery(areaToken, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.participants_loaded", "Participants retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Returns the authenticated caller's roles, contact, profile, and minor wards.
    /// </summary>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The caller's profile summary.</returns>
    [HttpGet("me", Name = "associations.area.me")]
    [ProducesResponseType<ApiResponse<AreaMeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me(
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAreaMeQuery(areaToken), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.profile_loaded", "Profile retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Updates the caller's own contact data.
    /// </summary>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="payload">The contact update payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated contact summary.</returns>
    [HttpPut("me/contact", Name = "associations.area.me.contact")]
    [ProducesResponseType<ApiResponse<UpdateAreaContactResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> UpdateContact(
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        [FromBody] UpdateAreaContactPayload payload,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return UpdateContactCoreAsync(areaToken, payload, cancellationToken);
    }

    /// <summary>
    /// Lists authorizations for a minor ward as their guardian.
    /// </summary>
    /// <param name="id">The minor member identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The minor's authorizations.</returns>
    [HttpGet("members/{id:guid}/authorizations", Name = "associations.area.members.authorizations")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AreaAuthorizationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Authorizations(
        Guid id,
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMemberAuthorizationsQuery(areaToken, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.authorizations_loaded", "Authorizations retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Lists lesson and event occurrences for a member in a date range.
    /// </summary>
    /// <param name="id">The member identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="from">Optional start date.</param>
    /// <param name="to">Optional end date.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The scheduled occurrences.</returns>
    [HttpGet("members/{id:guid}/calendar", Name = "associations.area.members.calendar")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CourseOccurrenceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Calendar(
        Guid id,
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMemberCalendarQuery(areaToken, id, from, to), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.calendar_loaded", "Calendar retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Returns the member's current membership card and QR payload.
    /// </summary>
    /// <param name="id">The member identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The membership card details.</returns>
    [HttpGet("members/{id:guid}/card", Name = "associations.area.members.card")]
    [ProducesResponseType<ApiResponse<MemberCardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Card(
        Guid id,
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMemberCardQuery(areaToken, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.card_loaded", "Membership card retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Downloads the member's current digital membership card as PDF.
    /// </summary>
    /// <param name="id">The member identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file.</returns>
    [HttpGet("members/{id:guid}/card/pdf", Name = "associations.area.members.card.pdf")]
    [Produces("application/pdf")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CardPdf(
        Guid id,
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        CancellationToken cancellationToken)
    {
        var pdf = await mediator.Send(new GetMemberCardPdfQuery(areaToken, id), cancellationToken).ConfigureAwait(false);
        return File(pdf.Content.ToArray(), "application/pdf", pdf.FileName);
    }

    /// <summary>
    /// Updates a minor ward's contact data as their guardian.
    /// </summary>
    /// <param name="id">The minor member identifier.</param>
    /// <param name="areaToken">The X-Area-Token header.</param>
    /// <param name="payload">The contact update payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated contact summary.</returns>
    [HttpPut("members/{id:guid}/contact", Name = "associations.area.members.contact")]
    [ProducesResponseType<ApiResponse<UpdateAreaContactResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public Task<IActionResult> UpdateWardContact(
        Guid id,
        [FromHeader(Name = "X-Area-Token")] string? areaToken,
        [FromBody] UpdateAreaContactPayload payload,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return UpdateWardContactCoreAsync(id, areaToken, payload, cancellationToken);
    }

    private async Task<IActionResult> RecordInstructorAttendanceCoreAsync(
        Guid id,
        string? areaToken,
        RecordInstructorAttendancePayload payload,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new RecordInstructorAttendanceCommand(areaToken, id, payload.Date, payload.Entries),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.attendance_recorded", "Attendance recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> UpdateContactCoreAsync(
        string? areaToken,
        UpdateAreaContactPayload payload,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateAreaContactCommand(
                areaToken,
                payload.Email,
                payload.Email is not null,
                payload.Phone,
                payload.Phone is not null,
                payload.Address),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.contact_updated", "Contact updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> UpdateWardContactCoreAsync(
        Guid id,
        string? areaToken,
        UpdateAreaContactPayload payload,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new UpdateWardContactCommand(
                areaToken,
                id,
                payload.Email,
                payload.Email is not null,
                payload.Phone,
                payload.Phone is not null,
                payload.Address),
            cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.contact_updated", "Contact updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
