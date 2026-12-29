// <copyright file="ChildcareCareController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Childcare;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Childcare;

/// <summary>Notes, daily reports and meals.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/childcare")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ChildcareCareController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "childcare";

    /// <summary>Lists the notes, newest first.</summary>
    /// <param name="childId">Only this child.</param>
    /// <param name="date">Only this day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("notes", Name = "childcare.notes.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ChildcareNoteDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Notes([FromQuery(Name = "child_id")] Guid? childId, [FromQuery] DateOnly? date, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListChildcareNotesQuery(GridRequestReader.Read(Request.Query), childId, date), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("childcare.messages.notes_loaded", "Notes retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Records a note. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="command">The request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("notes", Name = "childcare.notes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ChildcareNoteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreNote([FromBody] CreateChildcareNoteCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.note_created", "Note recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Returns the day of a child as the family sees it.</summary>
    /// <param name="id">The child.</param>
    /// <param name="date">The day, yyyy-MM-dd; today when empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("children/{id:guid}/daily-report", Name = "childcare.children.daily-report")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ChildcareDailyReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DailyReport(Guid id, [FromQuery] string? date, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetChildcareDailyReportQuery(id, date), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.daily_report_loaded", "Daily report retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Returns the meals to prepare on a day.</summary>
    /// <param name="date">The day, yyyy-MM-dd.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("meals", Name = "childcare.meals")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ChildcareMealCountsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Meals([FromQuery] string? date, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetChildcareMealCountsQuery(date), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("childcare.messages.meals_loaded", "Meal counts retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
