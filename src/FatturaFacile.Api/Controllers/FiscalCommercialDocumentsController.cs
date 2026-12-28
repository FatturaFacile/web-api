// <copyright file="FiscalCommercialDocumentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalRetail;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Commercial documents of the point of sale.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-retail")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(FiscalRetailModule.Name)]
public sealed class FiscalCommercialDocumentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the commercial documents, newest first.</summary>
    /// <param name="documentType">The type filter.</param>
    /// <param name="gatewayStatus">The transmission filter.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("commercial-documents", Name = "api.v1.fiscal-retail.documents.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CommercialDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery(Name = "document_type")] string? documentType, [FromQuery(Name = "gateway_status")] string? gatewayStatus, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCommercialDocumentsQuery(GridRequestReader.Read(Request.Query), documentType, gatewayStatus, from, to), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("fiscal_retail.documents_retrieved", "Commercial documents retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Issues a numbered commercial document.</summary>
    /// <param name="body">The till sale or the lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("commercial-documents", Name = "api.v1.fiscal-retail.documents.store")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CommercialDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] IssueCommercialDocumentCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.document_issued", "Commercial document issued.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Shows a commercial document.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("commercial-documents/{id:guid}", Name = "api.v1.fiscal-retail.documents.show")]
    [ProducesResponseType<ApiResponse<CommercialDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCommercialDocumentQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.document_retrieved", "Commercial document retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sends a failed document again.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("commercial-documents/{id:guid}/retransmit", Name = "api.v1.fiscal-retail.documents.retransmit")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CommercialDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Retransmit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RetransmitCommercialDocumentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.document_retransmitted", "Commercial document retransmitted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Voids a whole sale document.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("commercial-documents/{id:guid}/void", Name = "api.v1.fiscal-retail.documents.void")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CommercialDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Void(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VoidCommercialDocumentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.void_issued", "Void document issued.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Returns goods of a sale document.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The quantities; all when empty.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("commercial-documents/{id:guid}/return", Name = "api.v1.fiscal-retail.documents.return")]
    [ModuleAccess(FiscalRetailModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CommercialDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Return(Guid id, [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] ReturnCommercialDocumentCommand? body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send((body ?? new ReturnCommercialDocumentCommand(Lines: null)) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_retail.return_issued", "Return document issued.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
