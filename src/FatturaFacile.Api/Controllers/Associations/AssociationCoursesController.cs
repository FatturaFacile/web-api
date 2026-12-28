// <copyright file="AssociationCoursesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Courses;
using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>Courses and events: calendar, participants, attendance and ticket check-in.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationCoursesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists courses and events (grid protocol).</summary>
    /// <param name="kind">The kind filter.</param>
    /// <param name="status">The status filter.</param>
    /// <param name="disciplineId">The discipline filter.</param>
    /// <param name="yearId">The year filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("courses", Name = "associations.courses.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CourseDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery] string? kind, [FromQuery] string? status, [FromQuery(Name = "discipline_id")] Guid? disciplineId, [FromQuery(Name = "year_id")] Guid? yearId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCoursesQuery(GridRequestReader.Read(Request.Query), kind, status, disciplineId, yearId), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.courses_loaded", "Courses retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a course or an event.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("courses", Name = "associations.courses.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CourseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] CourseFields payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return StoreCoreAsync(payload, cancellationToken);
    }

    /// <summary>Shows a course.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("courses/{id:guid}", Name = "associations.courses.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CourseDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCourseQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.course_loaded", "Course retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Updates a course or an event.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("courses/{id:guid}", Name = "associations.courses.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CourseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update(Guid id, [FromBody] CourseFields payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return UpdateCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Deletes a course or an event.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("courses/{id:guid}", Name = "associations.courses.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteCourseCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the lessons of a course in a period.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("courses/{id:guid}/calendar", Name = "associations.courses.calendar")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CourseOccurrenceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Calendar(Guid id, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCourseCalendarQuery(id, from, to), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.calendar_loaded", "Calendar retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the attendance of a course (grid protocol).</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="date">The day filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("courses/{id:guid}/attendance", Name = "associations.courses.attendance.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CourseAttendanceDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Attendance(Guid id, [FromQuery] DateOnly? date, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCourseAttendanceQuery(id, date, GridRequestReader.Read(Request.Query, 100)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.attendance_loaded", "Attendance retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Records the attendance of a day.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("courses/{id:guid}/attendance", Name = "associations.courses.attendance.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AttendanceEntryResultDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> RecordAttendance(Guid id, [FromBody] RecordCourseAttendancePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return RecordAttendanceCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Books the resource of a course for its lessons.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("courses/{id:guid}/book-lessons", Name = "associations.courses.book-lessons")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BookLessonsResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> BookLessons(Guid id, [FromBody] BookCourseLessonsPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return BookLessonsCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Checks a ticket in at the entrance of an event.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("courses/{id:guid}/check-in", Name = "associations.courses.check-in")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EventRegistrationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> CheckIn(Guid id, [FromBody] CheckInTicketPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return CheckInCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Enrols a person, on the waiting list when the course is full.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("courses/{id:guid}/enrolments", Name = "associations.courses.enrolments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CourseEnrolmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Enrol(Guid id, [FromBody] CourseMemberPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return EnrolCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Withdraws a participant.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("course-enrolments/{id:guid}/withdraw", Name = "associations.course-enrolments.withdraw")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CourseEnrolmentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Withdraw(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new WithdrawCourseParticipantCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.participant_withdrawn", "Participant withdrawn", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes an instructor from a course.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("course-instructors/{id:guid}", Name = "associations.course-instructors.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveInstructor(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemoveCourseInstructorCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Removes a schedule from a course.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("course-schedules/{id:guid}", Name = "associations.course-schedules.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveSchedule(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemoveCourseScheduleCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Removes a suspension from a course.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>204.</returns>
    [HttpDelete("course-suspensions/{id:guid}", Name = "associations.course-suspensions.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveSuspension(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new RemoveCourseSuspensionCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Assigns an instructor to a course.</summary>
    /// <param name="id">The course.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("courses/{id:guid}/instructors", Name = "associations.courses.instructors.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CourseInstructorDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> AssignInstructor(Guid id, [FromBody] CourseMemberPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return AssignInstructorCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Lists the registrations of an event.</summary>
    /// <param name="id">The event.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("courses/{id:guid}/registrations", Name = "associations.courses.registrations")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EventRegistrationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Registrations(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCourseRegistrationsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.registrations_loaded", "Registrations retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds a lesson time to a course.</summary>
    /// <param name="id">The course.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("courses/{id:guid}/schedules", Name = "associations.courses.schedules.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CourseScheduleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> AddSchedule(Guid id, [FromBody] CourseSchedulePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return AddScheduleCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Pauses a course between two dates.</summary>
    /// <param name="id">The course.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("courses/{id:guid}/suspensions", Name = "associations.courses.suspensions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CourseSuspensionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> AddSuspension(Guid id, [FromBody] CourseSuspensionPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return AddSuspensionCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Adds a ticket type to an event.</summary>
    /// <param name="id">The course.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("courses/{id:guid}/ticket-types", Name = "associations.courses.ticket-types.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TicketTypeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> AddTicketType(Guid id, [FromBody] TicketTypePayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return AddTicketTypeCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Cancels an event registration; the place goes to the waiting list.</summary>
    /// <param name="id">The registration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("event-registrations/{id:guid}/cancel", Name = "associations.event-registrations.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EventRegistrationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelRegistration(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CancelEventRegistrationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.registration_cancelled", "Registration cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> StoreCoreAsync(CourseFields payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveCourseCommand(Id: null, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.course_created", "Course created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> UpdateCoreAsync(Guid id, CourseFields payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveCourseCommand(id, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.course_updated", "Course updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> RecordAttendanceCoreAsync(Guid id, RecordCourseAttendancePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecordCourseAttendanceCommand(id, payload.Date, payload.Entries), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.attendance_recorded", "Attendance recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> BookLessonsCoreAsync(Guid id, BookCourseLessonsPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new BookCourseLessonsCommand(id, payload.From, payload.To), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.lessons_booked", "Lessons booked", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> CheckInCoreAsync(Guid id, CheckInTicketPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CheckInEventTicketCommand(id, payload.TicketCode), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.ticket_checked_in", "Ticket checked in", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> EnrolCoreAsync(Guid id, CourseMemberPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new EnrolCourseParticipantCommand(id, payload.MemberId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.participant_enrolled", "Participant enrolled", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> AssignInstructorCoreAsync(Guid id, CourseMemberPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AssignCourseInstructorCommand(id, payload.MemberId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.instructor_assigned", "Instructor assigned", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> AddScheduleCoreAsync(Guid id, CourseSchedulePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AddCourseScheduleCommand(id, payload.Pattern, payload.Weekday, payload.OnDate, payload.StartsAt, payload.EndsAt, payload.ResourceId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.schedule_added", "Schedule added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> AddSuspensionCoreAsync(Guid id, CourseSuspensionPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AddCourseSuspensionCommand(id, payload.StartsOn, payload.EndsOn, payload.Reason), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.suspension_added", "Course suspended", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> AddTicketTypeCoreAsync(Guid id, TicketTypePayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AddTicketTypeCommand(id, payload.Name, payload.Price, payload.Quantity), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.ticket_type_added", "Ticket type added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
