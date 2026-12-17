// <copyright file="QualityMaintenanceNcrsController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.QualityMaintenance.EightD;
using FatturaFacile.Application.QualityMaintenance.Ncrs;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Non-conformities with their quality-maintenance details.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/qmc/ncrs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityMaintenanceNcrsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality_maintenance";

    /// <summary>Lists the non-conformities.</summary>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A page of non-conformities.</returns>
    [HttpGet(Name = "qmc.ncrs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<QmcNcrDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
        Guid? Id(string key) => Guid.TryParse(Text(key), out var id) ? id : null;
        DateOnly? Day(string key) => DateOnly.TryParseExact(Text(key), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null;
        var filters = new NcrFilters
        {
            Status = Text("status"),
            Severity = Text("severity"),
            Source = Text("source"),
            OwnerId = Id("owner_id"),
            From = Day("from"),
            To = Day("to"),
            Search = Text("q"),
            ExtendedStatus = Text("extended_status"),
            ProductId = Id("product_id"),
            LotNumber = Text("lot_number"),
            Overdue = string.Equals(Text("overdue"), "1", StringComparison.Ordinal) || string.Equals(Text("overdue"), "true", StringComparison.OrdinalIgnoreCase),
        };
        var result = await mediator.Send(new ListQmcNcrsQuery(GridRequestReader.Read(Request.Query), filters), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("qmc.message.ncrs", "Non-conformities", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Raises a non-conformity with its details.</summary>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The non-conformity.</returns>
    [HttpPost(Name = "qmc.ncrs.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QmcNcrDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateQmcNcrCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcNcrPayload.CreationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.ncr_saved", "Non-conformity saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads a non-conformity.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The non-conformity.</returns>
    [HttpGet("{id:guid}", Name = "qmc.ncrs.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<QmcNcrDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetQmcNcrQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.ncr", "Non-conformity", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the details of an open non-conformity.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The non-conformity.</returns>
    [HttpPut("{id:guid}/details", Name = "qmc.ncrs.details")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QmcNcrDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Details(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateQmcNcrDetailsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcNcrPayload.ChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.ncr_saved", "Non-conformity saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Applies the containment.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The fields.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The non-conformity.</returns>
    [HttpPost("{id:guid}/containment", Name = "qmc.ncrs.containment")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<QmcNcrDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Containment(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ContainQmcNcrCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcNcrPayload.ContainmentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.ncr_contained", "Containment applied", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Opens the 8D report of a non-conformity.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The optional header.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The report.</returns>
    [HttpPost("{id:guid}/escalate-to-8d", Name = "qmc.ncrs.escalate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EightDDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Escalate(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<EscalateNcrToEightDCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QmcNcrPayload.EscalationAsync(id, body ?? default, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("qmc.message.eight_d_opened", "8D report opened", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
