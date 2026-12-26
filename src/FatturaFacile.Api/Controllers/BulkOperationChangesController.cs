// <copyright file="BulkOperationChangesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BulkOperations;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.BulkOperations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Exports and bulk updates.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(BulkOperationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BulkOperationChangesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Exports the records of an entity; download the file from the operation.</summary>
    /// <param name="input">The entity, format, columns, filters and search.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The finished operation.</returns>
    [HttpPost("exports", Name = "createBulkExport")]
    [ModuleAccess(BulkOperationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BulkOperationDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Export([FromBody] BulkExportInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateBulkExportCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.export_started", "Export started.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(result, message));
    }

    /// <summary>Shows what a bulk update would change, without writing.</summary>
    /// <param name="input">The selection and the changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of records and a sample.</returns>
    [HttpPost("bulk-updates/preview", Name = "previewBulkUpdate")]
    [ModuleAccess(BulkOperationRoutes.Module)]
    [ProducesResponseType<ApiResponse<BulkUpdatePreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Preview([FromBody] BulkUpdateInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PreviewBulkUpdateQuery(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.update_preview_ready", "Update preview ready.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the selected records; the operation can be rolled back.</summary>
    /// <param name="input">The selection and the changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The finished operation.</returns>
    [HttpPost("bulk-updates", Name = "createBulkUpdate")]
    [ModuleAccess(BulkOperationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BulkOperationDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update([FromBody] BulkUpdateInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExecuteBulkUpdateCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("bulk_operations.messages.update_started", "Bulk update started.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(result, message));
    }
}
