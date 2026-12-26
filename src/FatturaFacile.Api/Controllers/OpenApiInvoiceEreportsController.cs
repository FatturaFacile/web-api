// <copyright file="OpenApiInvoiceEreportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.OpenApiInvoice;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The French e-reporting and payment notifications.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(OaiRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OpenApiInvoiceEreportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the reports and payment notifications.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet("ereports", Name = "openapi-invoice.ereports.index")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OaiEreportDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListOaiEreportsQuery(GridRequestReader.Read(Request.Query), query.ReadText("kind"), query.ReadText("state"), query.ReadText("fiscal_id"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("openapi_invoice.messages.listed", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Submits a transaction or payment report.</summary>
    /// <param name="body">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the report.</returns>
    [HttpPost("ereports", Name = "openapi-invoice.ereports.store")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiEreportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var report = await mediator.Send(new CreateOaiEreportCommand(OaiRoutes.Body(body)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.ereport_created", "Report submitted.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(report, message));
    }

    /// <summary>Mirrors the remote reports.</summary>
    /// <param name="body">The optional filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("ereports/sync", Name = "openapi-invoice.ereports.sync")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiSyncResultDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Sync([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OaiEreportSyncBody? body, CancellationToken cancellationToken)
    {
        var command = new SyncOaiEreportsCommand(body?.FiscalId, body?.State, body?.Type, body?.Kind);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.synced", "Synchronised.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a report.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpGet("ereports/{id:guid}", Name = "openapi-invoice.ereports.show")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<OaiEreportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var report = await mediator.Send(new GetOaiEreportQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.loaded", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }

    /// <summary>Reads a report again from the service.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpPost("ereports/{id:guid}/refresh", Name = "openapi-invoice.ereports.refresh")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiEreportDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Refresh(Guid id, CancellationToken cancellationToken)
    {
        var report = await mediator.Send(new RefreshOaiEreportCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.refreshed", "Refreshed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }

    /// <summary>Tells the platform an invoice was paid.</summary>
    /// <param name="body">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the notification.</returns>
    [HttpPost("payment-notifications", Name = "openapi-invoice.payment-notifications.store")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiEreportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> NotifyPayment([FromBody] OaiPaymentNotificationBody body, CancellationToken cancellationToken)
    {
        var command = new NotifyOaiPaymentCommand(body?.InvoiceId, body?.DocumentNumber);
        var report = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.payment_notified", "Payment notification recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(report, message));
    }
}
