// <copyright file="EbillTransmissionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SwissEbill;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SwissEbill.Transmissions;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Sending invoices through the Swiss eBill network and following them (Laravel "EbillTransmissionController", module
/// "swiss_ebill").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/swiss-ebill")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EbillTransmissionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "swiss_ebill";
    private const string PayloadHashHeader = "X-Payload-Sha256";

    /// <summary>
    /// Counts and amounts per stage of the monitoring dashboard.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the figures.</returns>
    [HttpGet("dashboard", Name = "swiss-ebill.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EbillDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var dashboard = await mediator.Send(new GetEbillDashboardQuery(EbillTransmissionFilterPayload.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(dashboard, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Lists the transmissions, newest first unless the grid sorts them otherwise.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of transmissions.</returns>
    [HttpGet("transmissions", Name = "swiss-ebill.transmissions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EbillTransmissionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListEbillTransmissionsQuery(GridRequestReader.Read(Request.Query), EbillTransmissionFilterPayload.Read(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("swiss_ebill.messages.listed", "Records retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Gets a transmission with its audit trail.
    /// </summary>
    /// <param name="id">The transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the transmission.</returns>
    [HttpGet("transmissions/{id:guid}", Name = "swiss-ebill.transmissions.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EbillTransmissionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var transmission = await mediator.Send(new GetEbillTransmissionQuery(id), cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(transmission, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Downloads the stored XML; the download is added to the audit trail.
    /// </summary>
    /// <param name="id">The transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML file with its SHA-256 in the "X-Payload-Sha256" header.</returns>
    [HttpGet("transmissions/{id:guid}/payload", Name = "swiss-ebill.transmissions.payload")]
    [ModuleAccess(Module)]
    [Produces("application/xml")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Payload(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadEbillPayloadCommand(id), cancellationToken).ConfigureAwait(false);
        Response.Headers[PayloadHashHeader] = file.Sha256;
        return File(Encoding.UTF8.GetBytes(file.Xml), "application/xml; charset=UTF-8", file.FileName);
    }

    /// <summary>
    /// Sends a new version of a rejected, failed or cancelled eBill.
    /// </summary>
    /// <param name="id">The superseded transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202 with the new transmission.</returns>
    [HttpPost("transmissions/{id:guid}/revise", Name = "swiss-ebill.transmissions.revise")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillTransmissionDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Revise(Guid id, CancellationToken cancellationToken)
    {
        var transmission = await mediator.Send(new ReviseEbillTransmissionCommand(id), cancellationToken).ConfigureAwait(false);
        return await QueuedAsync(transmission, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends the same payload of a technically failed transmission again.
    /// </summary>
    /// <param name="id">The transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202 with the transmission.</returns>
    [HttpPost("transmissions/{id:guid}/retry", Name = "swiss-ebill.transmissions.retry")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillTransmissionDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Retry(Guid id, CancellationToken cancellationToken)
    {
        var transmission = await mediator.Send(new RetryEbillTransmissionCommand(id), cancellationToken).ConfigureAwait(false);
        return await QueuedAsync(transmission, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Recalls an eBill the debtor has not decided on.
    /// </summary>
    /// <param name="id">The transmission.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the cancelled transmission.</returns>
    [HttpPost("transmissions/{id:guid}/cancel", Name = "swiss-ebill.transmissions.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillTransmissionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var transmission = await mediator.Send(new CancelEbillTransmissionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_ebill.messages.transmission_cancelled", "The eBill was recalled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(transmission, message));
    }

    /// <summary>
    /// Gets the transmissions of an invoice and what keeps it from being sent.
    /// </summary>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the eBill view of the invoice.</returns>
    [HttpGet("invoices/{id:guid}", Name = "swiss-ebill.invoices.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<InvoiceEbillDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Invoice(Guid id, CancellationToken cancellationToken)
    {
        var view = await mediator.Send(new GetInvoiceEbillQuery(id), cancellationToken).ConfigureAwait(false);
        return await LoadedAsync(view, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Sends an invoice through eBill. A gateway failure leaves a "failed_technical" transmission that can be retried.
    /// </summary>
    /// <param name="id">The invoice.</param>
    /// <param name="body">The optional issuer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>202 with the transmission.</returns>
    [HttpPost("invoices/{id:guid}/send", Name = "swiss-ebill.invoices.send")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EbillTransmissionDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Send(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, CancellationToken cancellationToken)
    {
        var command = EbillSendPayload.Read(id, JsonBody.OrEmpty(body));
        var transmission = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await QueuedAsync(transmission, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> LoadedAsync<T>(T data, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("swiss_ebill.messages.loaded", "Record retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }

    private async Task<IActionResult> QueuedAsync(EbillTransmissionDto transmission, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("swiss_ebill.messages.transmission_queued", "The invoice was queued for eBill delivery.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status202Accepted, ApiResponse.Success(transmission, message));
    }
}
