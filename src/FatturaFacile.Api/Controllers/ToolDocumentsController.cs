// <copyright file="ToolDocumentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Tools;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Tools;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The private drafts of the utilities of the "Tools" section.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ToolsRoutes.Root + "/{tool}/documents")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ToolDocumentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the drafts of the current user.</summary>
    /// <param name="tool">The tool.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of drafts without their content, or the values of a column.</returns>
    [HttpGet(Name = "tools.documents.index")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ToolDocumentSummaryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> List(string tool, CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query);
        var result = await mediator.Send(new ListToolDocumentsQuery(tool, grid), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("tools.messages.documents_listed", "Drafts loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows a draft.</summary>
    /// <param name="tool">The tool.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft.</returns>
    [HttpGet("{id:guid}", Name = "tools.documents.show")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<ApiResponse<ToolDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(string tool, Guid id, CancellationToken cancellationToken)
    {
        var document = await mediator.Send(new GetToolDocumentQuery(tool, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tools.messages.document_loaded", "Draft loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(document, message));
    }

    /// <summary>Creates a draft.</summary>
    /// <param name="tool">The tool.</param>
    /// <param name="input">The draft.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the draft.</returns>
    [HttpPost(Name = "tools.documents.store")]
    [ModuleAccess(ToolsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ToolDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create(string tool, [FromBody] ToolDocumentInput input, CancellationToken cancellationToken)
    {
        var document = await mediator.Send(new CreateToolDocumentCommand(tool, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tools.messages.document_created", "Draft created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(document, message));
    }

    /// <summary>Replaces the content of a draft.</summary>
    /// <param name="tool">The tool.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The new content and the version it is based on.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The draft; 409 when it was changed in the meantime.</returns>
    [HttpPut("{id:guid}", Name = "tools.documents.update")]
    [ModuleAccess(ToolsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ToolDocumentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(string tool, Guid id, [FromBody] ToolDocumentInput input, CancellationToken cancellationToken)
    {
        var document = await mediator.Send(new UpdateToolDocumentCommand(tool, id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tools.messages.document_updated", "Draft saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(document, message));
    }

    /// <summary>Deletes a draft.</summary>
    /// <param name="tool">The tool.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A confirmation.</returns>
    [HttpDelete("{id:guid}", Name = "tools.documents.destroy")]
    [ModuleAccess(ToolsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Delete(string tool, Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteToolDocumentCommand(tool, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tools.messages.document_deleted", "Draft deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
