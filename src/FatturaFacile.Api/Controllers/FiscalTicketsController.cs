// <copyright file="FiscalTicketsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Sales tickets of the till.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-retail/pos/tickets")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(FiscalRetailModule.Name)]
public sealed class FiscalTicketsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Sells a ticket, applying the active promotions and splitting the payment across methods.</summary>
    /// <param name="body">The ticket.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 for a new sale, 200 for the sale already registered under the same client key.</returns>
    [HttpPost("", Name = "api.v1.fiscal-retail.pos.tickets.store")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RetailTicketDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<RetailTicketDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] CreateRetailTicketCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return StoreCoreAsync(body, cancellationToken);
    }

    /// <summary>Shows a ticket with its payments, promotions and what can still be returned.</summary>
    /// <param name="id">The sale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ticket.</returns>
    [HttpGet("{id:guid}", Name = "api.v1.fiscal-retail.pos.tickets.show")]
    [ProducesResponseType<ApiResponse<RetailTicketDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRetailTicketQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.ticket_retrieved", "Ticket retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> StoreCoreAsync(CreateRetailTicketCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.ticket_recorded", "Ticket registered.", cancellationToken).ConfigureAwait(false);
        return StatusCode(result.Created ? StatusCodes.Status201Created : StatusCodes.Status200OK, ApiResponse.Success(result.Ticket, message));
    }
}
