// <copyright file="FiscalTerminalsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.PointOfSale;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Configuration of the tills.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-retail/pos/terminals")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(FiscalRetailModule.Name)]
public sealed class FiscalTerminalsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the tills.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tills.</returns>
    [HttpGet("", Name = "api.v1.fiscal-retail.pos.terminals.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RetailTerminalDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRetailTerminalsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("fiscal_retail.terminals_retrieved", "Tills retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows a till.</summary>
    /// <param name="id">The till.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration.</returns>
    [HttpGet("{id:guid}", Name = "api.v1.fiscal-retail.pos.terminals.show")]
    [ProducesResponseType<ApiResponse<RetailTerminalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRetailTerminalQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.terminal_retrieved", "Till retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Registers a till.</summary>
    /// <param name="body">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The till.</returns>
    [HttpPost("", Name = "api.v1.fiscal-retail.pos.terminals.store")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RetailTerminalDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] SaveRetailTerminalCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.terminal_created", "Till registered.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Replaces the configuration of a till.</summary>
    /// <param name="id">The till.</param>
    /// <param name="body">The new configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed till.</returns>
    [HttpPut("{id:guid}", Name = "api.v1.fiscal-retail.pos.terminals.update")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RetailTerminalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update(Guid id, [FromBody] SaveRetailTerminalCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return UpdateCoreAsync(body with { Id = id }, cancellationToken);
    }

    /// <summary>Removes a till that has no open session; its sales and sessions stay.</summary>
    /// <param name="id">The till.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "api.v1.fiscal-retail.pos.terminals.destroy")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePosTerminalCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    private async Task<IActionResult> UpdateCoreAsync(SaveRetailTerminalCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.terminal_updated", "Till updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
