// <copyright file="DataExportSchedulesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DataExport;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.DataExport;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The recurring exports (module "exports").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(DataExportRoutes.Root + "/schedules")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DataExportSchedulesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the schedules.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored schedules.</returns>
    [HttpGet(Name = "exports.schedules.index")]
    [ModuleAccess(DataExportRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DataExportScheduleDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListExportSchedulesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_export.messages.schedules_listed", "Schedules loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a schedule; it first runs tomorrow.</summary>
    /// <param name="request">The schedule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored schedule.</returns>
    [HttpPost(Name = "exports.schedules.store")]
    [ModuleAccess(DataExportRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DataExportScheduleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] ExportScheduleRequest request, CancellationToken cancellationToken)
    {
        var command = new SaveExportScheduleCommand(Id: null, request?.Dataset, request?.Frequency, request?.Period, request?.IsActive);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_export.messages.schedule_created", "Schedule created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes a schedule.</summary>
    /// <param name="id">The schedule.</param>
    /// <param name="request">The new values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored schedule.</returns>
    [HttpPut("{id:guid}", Name = "exports.schedules.update")]
    [ModuleAccess(DataExportRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DataExportScheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] ExportScheduleRequest request, CancellationToken cancellationToken)
    {
        var command = new SaveExportScheduleCommand(id, request?.Dataset, request?.Frequency, request?.Period, request?.IsActive);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_export.messages.schedule_updated", "Schedule updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a schedule.</summary>
    /// <param name="id">The schedule.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A confirmation message.</returns>
    [HttpDelete("{id:guid}", Name = "exports.schedules.destroy")]
    [ModuleAccess(DataExportRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteExportScheduleCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_export.messages.schedule_deleted", "Schedule deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }
}
