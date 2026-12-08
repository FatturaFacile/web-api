// <copyright file="FpaDocumentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Sdi;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sdi.Documents;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The electronic invoice envelopes (Laravel "FpaDocumentController", module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fpa-documents")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class FpaDocumentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = SalesOrdersController.Module;

    /// <summary>
    /// Lists the envelopes with the cockpit counters.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the page.</returns>
    [HttpGet("", Name = "fpa-documents.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FpaDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new LedgerQueryReader(Request.Query);
        var query = new ListFpaDocumentsQuery(reader.ReadString("direction"), reader.ReadString("status"), reader.ReadInt("page"), reader.ReadInt("per_page"));
        reader.ThrowIfInvalid();
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.envelopes_list", "Electronic invoices retrieved", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(result.Page.ToMeta(), StringComparer.Ordinal) { ["kpi"] = result.Kpi };
        return Ok(ApiResponse.Success(result.Page.Items, message, meta));
    }

    /// <summary>
    /// Shows an envelope with its receipts.
    /// </summary>
    /// <param name="id">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the envelope.</returns>
    [HttpGet("{id:guid}", Name = "fpa-documents.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FpaDocumentDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var document = await mediator.Send(new GetFpaDocumentQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.envelope_retrieved", "Electronic invoice retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(document, message));
    }

    /// <summary>
    /// Renders the stored file as HTML.
    /// </summary>
    /// <param name="id">The envelope.</param>
    /// <param name="style">The stylesheet, optional.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the HTML page.</returns>
    [HttpGet("{id:guid}/render", Name = "fpa-documents.render")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Preview(Guid id, [FromQuery] string? style, CancellationToken cancellationToken)
    {
        var html = await mediator.Send(new RenderFpaDocumentQuery(id, style), cancellationToken).ConfigureAwait(false);
        return SdiHtmlResponse.Create(HttpContext, html);
    }

    /// <summary>
    /// Creates a revision of a rejected envelope.
    /// </summary>
    /// <param name="id">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the revision.</returns>
    [HttpPost("{id:guid}/resubmit", Name = "fpa-documents.resubmit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FpaDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resubmit(Guid id, CancellationToken cancellationToken)
    {
        var revision = await mediator.Send(new ResubmitFpaDocumentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.revision_created", "Revision created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(revision, message));
    }

    /// <summary>
    /// Corrects a rejected envelope and sends the invoice again.
    /// </summary>
    /// <param name="id">The envelope.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the new envelope.</returns>
    [HttpPost("{id:guid}/resubmit-and-send", Name = "fpa-documents.resubmit-and-send")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FpaDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> ResubmitAndSend(Guid id, CancellationToken cancellationToken)
    {
        var document = await mediator.Send(new ResubmitAndSendFpaDocumentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.resubmitted", "Invoice resubmitted", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(document, message));
    }

    /// <summary>
    /// Applies a simulated SDI receipt, when the sandbox simulator of the tenant is on.
    /// </summary>
    /// <param name="id">The envelope.</param>
    /// <param name="body">The receipt to simulate.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the envelope.</returns>
    [HttpPost("{id:guid}/simulate", Name = "fpa-documents.simulate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FpaDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Simulate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SimulateSdiNotificationCommand> validator, CancellationToken cancellationToken)
    {
        var payload = SimulateSdiNotificationPayload.Parse(body);
        var command = await payload.EnsureTypesAsync(payload.ToCommand(id), validator, cancellationToken).ConfigureAwait(false);
        var document = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sdi.messages.receipt_applied", "Receipt applied", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(document, message));
    }
}
