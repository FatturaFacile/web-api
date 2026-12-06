// <copyright file="PrivacyRopaGovernanceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Privacy.Governance;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Privacy.Governance.Ropa;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The record of processing activities (RoPA, Laravel "RopaController", module "system").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/privacy/ropa")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrivacyRopaGovernanceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = PrivacyBreachesGovernanceController.Module;

    /// <summary>
    /// Lists the activities by code with the grid protocol.
    /// </summary>
    /// <param name="legalBasis">Restricts the activities to a legal basis.</param>
    /// <param name="crossBorder">Restricts the activities to those with or without transfers to other countries.</param>
    /// <param name="isActive">Restricts the activities to the active or inactive ones.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "privacy.governance.ropa.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RopaRecordDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "legal_basis")] string? legalBasis,
        [FromQuery(Name = "cross_border")] string? crossBorder,
        [FromQuery(Name = "is_active")] string? isActive,
        CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query, PrivacyBreachesGovernanceController.DefaultPerPage);
        var result = await mediator.Send(new ListRopaRecordsQuery(grid, legalBasis, crossBorder, isActive), cancellationToken).ConfigureAwait(false);
        return Ok(GridRequestReader.ToResponse(result));
    }

    /// <summary>
    /// Creates an activity. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The activity fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created activity.</returns>
    [HttpPost("", Name = "privacy.governance.ropa.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RopaRecordDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveRopaRecordCommand> validator, CancellationToken cancellationToken)
    {
        var payload = RopaRecordPayload.Parse(body);
        var record = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.ropa_created", "Processing activity registered successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(record, message));
    }

    /// <summary>
    /// Exports the register as "pdf" (default) or "xlsx".
    /// </summary>
    /// <param name="format">The export format.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("export", Name = "privacy.governance.ropa.export")]
    [ModuleAccess(Module)]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Export([FromQuery] string? format, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportRopaRegistryQuery(format), cancellationToken).ConfigureAwait(false);
        return File(file.Content, file.ContentType, file.FileName);
    }

    /// <summary>
    /// Seeds the default activities and retention rules, skipping those that exist.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The counts.</returns>
    [HttpPost("seed-defaults", Name = "privacy.governance.ropa.seed-defaults")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RopaSeedResultDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> SeedDefaults(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SeedDefaultRopaTemplatesCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.ropa_seeded", "Default processing activities seeded successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Updates an activity; every field is optional.
    /// </summary>
    /// <param name="id">The activity identifier.</param>
    /// <param name="body">The activity fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The activity.</returns>
    [HttpPut("{id:guid}", Name = "privacy.governance.ropa.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RopaRecordDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveRopaRecordCommand> validator, CancellationToken cancellationToken)
    {
        var payload = RopaRecordPayload.Parse(body, id);
        var record = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.ropa_updated", "Processing activity updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(record, message));
    }

    /// <summary>
    /// Deletes an activity.
    /// </summary>
    /// <param name="id">The activity identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "privacy.governance.ropa.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteRopaRecordCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
