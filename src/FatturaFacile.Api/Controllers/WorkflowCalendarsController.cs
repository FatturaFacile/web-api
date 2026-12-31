// <copyright file="WorkflowCalendarsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Api.Workflows;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Workflows.Calendars;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The business calendars the approval time limits are counted on.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(WorkflowRoutes.Calendars)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WorkflowCalendarsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The calendars, the default one first.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "workflows.calendars.index")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowCalendarDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListWorkflowCalendarsQuery(GridRequestReader.Read(Request.Query, 100)), cancellationToken).ConfigureAwait(false);
        return result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync("calendarsListed", "Calendars retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Creates a calendar.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "workflows.calendars.store")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowCalendarDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store(
        [FromBody] JsonElement body,
        [FromServices] IValidator<CreateWorkflowCalendarCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowCalendarPayload.ReadNewAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("calendarCreated", "Calendar created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a calendar.</summary>
    /// <param name="id">The calendar.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "workflows.calendars.update")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowCalendarDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<UpdateWorkflowCalendarCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowCalendarPayload.ReadChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("calendarUpdated", "Calendar updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The holidays of a calendar.</summary>
    /// <param name="id">The calendar.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/holidays", Name = "workflows.calendars.holidays.index")]
    [ModuleAccess(WorkflowRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WorkflowHolidayDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Holidays(Guid id, CancellationToken cancellationToken)
    {
        var year = new QueryReader(Request.Query).ReadInt("year");
        var result = await mediator.Send(new ListWorkflowHolidaysQuery(id, year), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("holidaysListed", "Holidays retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds a holiday; a day already listed is updated.</summary>
    /// <param name="id">The calendar.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/holidays", Name = "workflows.calendars.holidays.store")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowHolidayDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> StoreHoliday(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<CreateWorkflowHolidayCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowCalendarPayload.ReadHolidayAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("holidaySaved", "Holiday saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Removes a holiday.</summary>
    /// <param name="id">The calendar.</param>
    /// <param name="holidayId">The holiday.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}/holidays/{holidayId:guid}", Name = "workflows.calendars.holidays.destroy")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> DestroyHoliday(Guid id, Guid holidayId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteWorkflowHolidayCommand(id, holidayId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Writes the public holidays of a year.</summary>
    /// <param name="id">The calendar.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/seed-holidays", Name = "workflows.calendars.holidays.seed")]
    [ModuleAccess(WorkflowRoutes.DesignModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<WorkflowHolidaysWrittenDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SeedHolidays(
        Guid id,
        [FromBody] JsonElement body,
        [FromServices] IValidator<SeedWorkflowHolidaysCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await WorkflowCalendarPayload.ReadSeedAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("holidaysWritten", "Holidays written", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(WorkflowRoutes.Messages + key, fallback, cancellationToken);
}
