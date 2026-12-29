// <copyright file="AssociationLex398Controller.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.Lex398;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The register and ceiling of Law 398/1991.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationLex398Controller(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Records commercial income by hand.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entry.</returns>
    [HttpPost("lex398/entries", Name = "associations.lex398.entries.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<Lex398EntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Record([FromBody] RecordLex398EntryPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return RecordCoreAsync(payload, cancellationToken);
    }

    /// <summary>Commercial income of the year against the ceiling.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    [HttpGet("lex398/{year:int}/monitor", Name = "associations.lex398.monitor")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<Lex398MonitorDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Monitor(int year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLex398MonitorQuery(year), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.lex398_loaded", "Register retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The simplified register of the year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The register.</returns>
    [HttpGet("lex398/{year:int}/register", Name = "associations.lex398.register")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<Lex398RegisterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Register(int year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLex398RegisterQuery(year), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.lex398_loaded", "Register retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The simplified register of the year as CSV.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("lex398/{year:int}/register/csv", Name = "associations.lex398.register.csv")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Csv(int year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetLex398RegisterCsvQuery(year), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>Copies into the register the posted invoices of the year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries added.</returns>
    [HttpPost("lex398/{year:int}/sync-invoices", Name = "associations.lex398.sync-invoices")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<Lex398SyncResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sync(int year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SyncLex398InvoicesCommand(year), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.lex398_synced", "Invoices copied into the register", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> RecordCoreAsync(RecordLex398EntryPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecordLex398EntryCommand(payload.EntryDate, payload.DocumentNumber, payload.Counterparty, payload.Description, payload.TaxableAmount, payload.VatRate, payload.VatAmount), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.lex398_recorded", "Entry recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
