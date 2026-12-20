// <copyright file="ArubaNotificationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.ArubaEInvoicing;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The notifications of the SDI about the invoices sent and received through Aruba.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/aruba/notifications")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ArubaNotificationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = SalesOrdersController.Module;

    /// <summary>Lists the notifications, newest first; they carry their XML with "with_xml".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "aruba.notifications.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ArubaNotificationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListArubaNotificationsQuery(
            GridRequestReader.Read(Request.Query),
            query.ReadText("direction"),
            query.ReadText("type"),
            query.ReadText("search"),
            ArubaPayload.Flag(query, "with_xml"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "aruba.message.notifications_listed", "Aruba notifications retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows a notification; it carries its XML with "with_xml".</summary>
    /// <param name="id">The notification.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "aruba.notifications.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ArubaNotificationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var withXml = ArubaPayload.Flag(new QueryReader(Request.Query), "with_xml");
        var result = await mediator.Send(new GetArubaNotificationQuery(id, withXml), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.notification_loaded", "Aruba notification retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads a notification from Aruba; the XML it brings is kept on the notification when that has none.</summary>
    /// <param name="id">The notification.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/remote", Name = "aruba.notifications.remote")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ArubaNotificationRemoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Remote(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetArubaNotificationRemoteQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.notification_remote_loaded", "Aruba notification retrieved from Aruba.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
