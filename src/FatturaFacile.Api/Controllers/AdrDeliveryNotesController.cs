// <copyright file="AdrDeliveryNotesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DangerousGoods;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DangerousGoods;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The ADR evaluation of loads and delivery notes.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AdrDeliveryNotesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "dangerous_goods";

    /// <summary>Simulates the ADR evaluation of a load.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("adr/calculate-simulation", Name = "adr.simulate")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Simulate([FromBody] JsonElement body, [FromServices] IValidator<SimulateAdrCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DangerousGoodsPayload.SimulationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.simulated", "Simulation calculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Evaluates a delivery note.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("ddt/{id:guid}/adr-summary", Name = "adr.ddt.summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Summary(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDeliveryNoteAdrCommand { DeliveryNoteId = id, Language = DangerousGoodsPayload.Language(Request.Query) }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.loaded", "Record retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Assigns driver and vehicle to a delivery note.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPut("ddt/{id:guid}/adr-assignment", Name = "adr.ddt.assignment")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Assign(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AssignAdrTransportCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DangerousGoodsPayload.AssignmentAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.assigned", "Transport assigned.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Prints the written instructions of a delivery note.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("ddt/{id:guid}/adr-instructions-pdf", Name = "adr.ddt.instructions")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Instructions(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetAdrInstructionsQuery(id, DangerousGoodsPayload.Language(Request.Query)), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
