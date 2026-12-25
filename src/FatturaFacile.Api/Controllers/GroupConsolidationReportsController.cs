// <copyright file="GroupConsolidationReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.GroupConsolidation;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Worksheet, reconciliation, statements and exports of a consolidation.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GroupConsolidationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class GroupConsolidationReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The worksheet of accounts by entity and elimination phase.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/matrix", Name = "group-consolidation.matrix")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<MatrixDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Matrix(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMatrixQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>What is behind one cell; "account_code" and "column" choose it.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/matrix/cell", Name = "group-consolidation.matrix.cell")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<CellDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cell(Guid id, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(new GetMatrixCellQuery(id, query.ReadText("account_code"), query.ReadText("column")), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The intercompany balances of the current packages, compared.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/reconciliation", Name = "group-consolidation.reconciliation")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<ReconciliationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reconciliation(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetReconciliationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The consolidated statements of the last run.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/statements", Name = "group-consolidation.statements")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType<ApiResponse<StatementsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Statements(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetStatementsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("LOADED", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The worksheet, the statements and the journals as a workbook.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/export/xlsx", Name = "group-consolidation.export.xlsx")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ExportXlsx(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportConsolidationXlsxQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>The final balances and the totals as an XBRL instance.</summary>
    /// <param name="id">The perimeter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("perimeters/{id:guid}/export/xbrl", Name = "group-consolidation.export.xbrl")]
    [ModuleAccess(GroupConsolidationRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ExportXbrl(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportConsolidationXbrlQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("CONS.MSG." + key, fallback, cancellationToken);
}
