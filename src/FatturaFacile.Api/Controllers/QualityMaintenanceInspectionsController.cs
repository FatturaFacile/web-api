// <copyright file="QualityMaintenanceInspectionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.QualityMaintenance;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.QualityMaintenance.Inspections;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Inspections executed from the inspection plans, module "quality_maintenance".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/qmc/inspections")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityMaintenanceInspectionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality_maintenance";

    /// <summary>Lists the inspections, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "qmc.inspections.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<InspectionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
        Guid? Id(string key) => Guid.TryParse(Text(key), out var id) ? id : null;
        DateOnly? Day(string key) => DateOnly.TryParseExact(Text(key), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;
        var filters = new InspectionFilters
        {
            Status = Text("status"),
            Type = Text("type"),
            PlanId = Id("plan_id"),
            ReferenceType = Text("reference_type"),
            LotNumber = Text("lot_number"),
            InspectorId = Id("inspector_id"),
            From = Day("from"),
            To = Day("to"),
            Search = Text("q"),
        };
        var result = await mediator.Send(new ListInspectionsQuery(GridRequestReader.Read(Request.Query), filters), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("qmc.message.inspections", "Inspections", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Starts an inspection.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "qmc.inspections.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InspectionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<StartInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcInspectionPayload.StartAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.inspection_started", "Inspection started", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows an inspection.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "qmc.inspections.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InspectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetInspectionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.inspection", "Inspection", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records results.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}/results", Name = "qmc.inspections.results")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InspectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Results(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RecordInspectionResultsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcInspectionPayload.ResultsAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.results_recorded", "Results recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Completes an inspection.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/complete", Name = "qmc.inspections.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InspectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Complete(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CompleteInspectionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcInspectionPayload.CompletionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.inspection_completed", "Inspection completed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Raises the non-conformity of a completed inspection.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/ncr", Name = "qmc.inspections.ncr")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NonconformityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ncr(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RaiseInspectionNonconformityCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.ncr_raised", "Non-conformity raised", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
