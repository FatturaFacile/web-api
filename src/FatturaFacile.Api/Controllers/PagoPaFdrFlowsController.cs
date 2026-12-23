// <copyright file="PagoPaFdrFlowsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PagoPa;
using FatturaFacile.Api.PagoPaEbillHub;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The flows of the settlement (FdR) of PagoPA (Laravel "ReceiptAndFlowController", module "pagopa_ebill").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal/pagopa/fdr-flows")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PagoPaFdrFlowsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = EbillHubBillersController.Module;

    /// <summary>Lists the flows of the settlement, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "pagopa.fdr-flows.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PagoPaFdrFlowDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPagoPaFdrFlowsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "pagopa.message.fdr_flows_listed", "Flows of the settlement retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Imports a flow of the settlement sent as XML or JSON, in the "payload" field or in the "file" of a multipart form: its payment
    /// lines are matched with the debt positions by their payment identifier. A flow that was imported before is returned as it is.
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("import", Name = "pagopa.fdr-flows.import")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PagoPaFdrFlowDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Import([FromServices] IValidator<ImportPagoPaFdrFlowCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PagoPaPayload.IngestAsync(Request, (config, format, payload) => new ImportPagoPaFdrFlowCommand(config, format, payload), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.fdr_flow_imported", "Flow of the settlement imported.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a flow of the settlement with its payment lines.</summary>
    /// <param name="id">The flow.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "pagopa.fdr-flows.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PagoPaFdrFlowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPagoPaFdrFlowQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.fdr_flow_loaded", "Flow of the settlement retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Matches a flow with a bank credit, the one named in bank_statement_line_id or else the credit of the same amount nearest to the
    /// regulation date, and reconciles the receipts and debt positions it settles. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The flow.</param>
    /// <param name="body">The optional request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/reconcile", Name = "pagopa.fdr-flows.reconcile")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PagoPaFdrFlowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reconcile(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var command = PagoPaPayload.Reconcile(id, body, namedInBody: false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.fdr_flow_reconciled", "Flow of the settlement reconciled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
