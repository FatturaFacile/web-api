// <copyright file="ArubaInvoiceDetailsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.ArubaEInvoicing;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>One invoice sent or received through Aruba: its detail, its notifications, its files and its state at Aruba.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/aruba/invoices-{direction:regex(^(in|out)$)}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ArubaInvoiceDetailsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = SalesOrdersController.Module;

    /// <summary>Searches the invoices Aruba keeps, whether or not they were copied to the company.</summary>
    /// <param name="direction">The direction: "in" or "out".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("remote", Name = "aruba.invoices.remote")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ArubaRemotePage>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Remote(string direction, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new FindArubaRemoteInvoicesQuery(ArubaPayload.Search(direction, new QueryReader(Request.Query))), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.remote_listed", "Aruba invoices retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows an invoice with its notifications and answers; the notifications carry their XML with "with_xml".</summary>
    /// <param name="direction">The direction: "in" or "out".</param>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "aruba.invoices.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ArubaTransmissionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(string direction, Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetArubaTransmissionQuery(id, direction, WithXml()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.invoice_loaded", "Aruba invoice retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the notifications of the SDI about an invoice, oldest first.</summary>
    /// <param name="direction">The direction: "in" or "out".</param>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/notifications", Name = "aruba.invoices.notifications")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ArubaNotificationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Notifications(string direction, Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListArubaTransmissionNotificationsQuery(id, direction, WithXml()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.notifications_listed", "Aruba notifications retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the notifications of the SDI about an invoice from Aruba and keeps the new ones.</summary>
    /// <param name="direction">The direction: "in" or "out".</param>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/notifications/sync", Name = "aruba.invoices.notifications.sync")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ArubaTransmissionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> SyncNotifications(string direction, Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SyncArubaNotificationsCommand(id, direction, WithXml()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.notifications_synced", "Aruba notifications synchronized.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Streams the proof of preservation (PDD) of an invoice.</summary>
    /// <param name="direction">The direction: "in" or "out".</param>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/pdd", Name = "aruba.invoices.pdd")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Pdd(string direction, Guid id, CancellationToken cancellationToken) => FileAsync(direction, id, ArubaDownloadTypes.Pdd, cancellationToken);

    /// <summary>Renders the file of an invoice as a read-only HTML page.</summary>
    /// <param name="direction">The direction: "in" or "out".</param>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/preview", Name = "aruba.invoices.preview")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ArubaPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Preview(string direction, Guid id, CancellationToken cancellationToken)
    {
        var html = await mediator.Send(new PreviewArubaTransmissionQuery(id, direction), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.invoice_previewed", "Aruba invoice preview retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(new ArubaPreviewDto(html), message));
    }

    /// <summary>Reads the state of an invoice at Aruba.</summary>
    /// <param name="direction">The direction: "in" or "out".</param>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/refresh", Name = "aruba.invoices.refresh")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ArubaTransmissionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Refresh(string direction, Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RefreshArubaTransmissionCommand(id, direction, WithXml()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.invoice_refreshed", "Aruba invoice refreshed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Streams the XML file of an invoice.</summary>
    /// <param name="direction">The direction: "in" or "out".</param>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/xml", Name = "aruba.invoices.xml")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Xml(string direction, Guid id, CancellationToken cancellationToken) => FileAsync(direction, id, ArubaDownloadTypes.Xml, cancellationToken);

    /// <summary>Streams the ZIP archive of an invoice.</summary>
    /// <param name="direction">The direction: "in" or "out".</param>
    /// <param name="id">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/zip", Name = "aruba.invoices.zip")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Zip(string direction, Guid id, CancellationToken cancellationToken) => FileAsync(direction, id, ArubaDownloadTypes.Zip, cancellationToken);

    private bool WithXml() => ArubaPayload.Flag(new QueryReader(Request.Query), "with_xml");

    private async Task<IActionResult> FileAsync(string direction, Guid id, string document, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetArubaTransmissionFileQuery(id, direction, document), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
