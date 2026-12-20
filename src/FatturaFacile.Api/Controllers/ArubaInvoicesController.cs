// <copyright file="ArubaInvoicesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.ArubaEInvoicing;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The invoices sent and received through Aruba: the list, the answer of the buyer and the import of received invoices.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/aruba")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ArubaInvoicesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = SalesOrdersController.Module;

    /// <summary>Lists the invoices of one direction ("in" received, "out" issued), newest first.</summary>
    /// <param name="direction">The direction: "in" or "out".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("invoices-{direction:regex(^(in|out)$)}", Name = "aruba.invoices.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ArubaTransmissionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(string direction, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListArubaTransmissionsQuery(
            direction,
            GridRequestReader.Read(Request.Query),
            query.ReadText("status"),
            query.ReadText("search"),
            query.ReadDate("from"),
            query.ReadDate("to"),
            query.ReadText("imported"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "aruba.message.invoices_listed", "Aruba invoices retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Answers a received invoice: EC01 accepts it, EC02 refuses it (a description is required). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The received invoice.</param>
    /// <param name="body">The request body: esito and description.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("invoices-in/{id:guid}/esito", Name = "aruba.invoices-in.esito")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ArubaEsitoDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Esito(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SendArubaEsitoCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ArubaPayload.EsitoAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.esito_sent", "Buyer outcome sent.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Imports a received invoice as a supplier invoice; an invoice that was imported is returned as it is.</summary>
    /// <param name="id">The received invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("invoices-in/{id:guid}/import", Name = "aruba.invoices-in.import")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ArubaTransmissionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Import(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ImportArubaInvoiceCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.invoice_imported", "Aruba invoice imported.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
