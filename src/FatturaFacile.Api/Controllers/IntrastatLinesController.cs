// <copyright file="IntrastatLinesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Intrastat;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Intrastat;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The lines of the INTRASTAT declarations (Laravel "DeclarationLineController", module "intrastat").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/intrastat/declarations/{id:guid}/lines")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntrastatLinesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = IntrastatCodesController.Module;

    /// <summary>Adds a line to a declaration that was not submitted; the section is required. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("", Name = "intrastat.lines.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntrastatLineDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveIntrastatLineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntrastatPayload.LineAsync(id, lineId: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("intrastat.message.line_created", "INTRA declaration line created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a line of a declaration that was not submitted; a field that is not sent keeps its value, and the section cannot change.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="lineId">The line.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{lineId:guid}", Name = "intrastat.lines.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntrastatLineDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, Guid lineId, [FromBody] JsonElement body, [FromServices] IValidator<SaveIntrastatLineCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntrastatPayload.LineAsync(id, lineId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("intrastat.message.line_updated", "INTRA declaration line updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a line of a declaration that was not submitted.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="lineId">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("{lineId:guid}", Name = "intrastat.lines.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, Guid lineId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteIntrastatLineCommand(id, lineId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
