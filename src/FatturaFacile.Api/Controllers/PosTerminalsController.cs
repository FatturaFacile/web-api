// <copyright file="PosTerminalsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The tills of the point of sale.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/pos-terminal")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(PosModule.Name)]
public sealed class PosTerminalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the tills.</summary>
    /// <param name="active">"1" or "true" for tills in use only.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("terminals", Name = "api.v1.pos-terminal.terminals.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PosTerminalDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] string? active, CancellationToken cancellationToken)
    {
        var activeOnly = string.Equals(active, "1", StringComparison.Ordinal) || string.Equals(active, "true", StringComparison.OrdinalIgnoreCase);
        var result = await mediator.Send(new ListPosTerminalsQuery(activeOnly), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.listed", "POS data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a till.</summary>
    /// <param name="id">The till.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("terminals/{id:guid}", Name = "api.v1.pos-terminal.terminals.show")]
    [ProducesResponseType<ApiResponse<PosTerminalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPosTerminalQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.listed", "POS data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a till.</summary>
    /// <param name="body">The till.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("terminals", Name = "api.v1.pos-terminal.terminals.store")]
    [ModuleAccess(PosModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PosTerminalDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] SavePosTerminalCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.terminal_saved", "POS terminal saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Updates a till; only the values sent are changed.</summary>
    /// <param name="id">The till.</param>
    /// <param name="body">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("terminals/{id:guid}", Name = "api.v1.pos-terminal.terminals.update")]
    [ModuleAccess(PosModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PosTerminalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update(Guid id, [FromBody] SavePosTerminalCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return UpdateCoreAsync(id, body, cancellationToken);
    }

    /// <summary>Deletes a till without an open session.</summary>
    /// <param name="id">The till.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("terminals/{id:guid}", Name = "api.v1.pos-terminal.terminals.destroy")]
    [ModuleAccess(PosModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePosTerminalCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.terminal_deleted", "POS terminal deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    private async Task<IActionResult> UpdateCoreAsync(Guid id, SavePosTerminalCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body.For(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pos_terminal.terminal_saved", "POS terminal saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
