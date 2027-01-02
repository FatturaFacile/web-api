// <copyright file="SupplierSelfServiceInvoicesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Portal;
using FatturaFacile.Api.SupplierPortals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The home figures and the invoices of the signed-in supplier. Anonymous for the application: the bearer supplier session is checked in every handler.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-self-service")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class SupplierSelfServiceInvoicesController(ISender mediator) : ControllerBase
{
    /// <summary>What waits for the supplier.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("dashboard", Name = "supplier-self-service.dashboard")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSupplierDashboardQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>The invoices.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("invoices", Name = "supplier-self-service.invoices.index")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Invoices(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOwnInvoicesQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>One invoice with its three-way match.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("invoices/{id:guid}", Name = "supplier-self-service.invoices.show")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Invoice(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOwnInvoiceQuery(PortalHttpRequest.BearerToken(Request), id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Uploads an invoice.</summary>
    /// <param name="form">The multipart form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("invoices", Name = "supplier-self-service.invoices.store")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(SubmitOwnInvoiceCommandValidator.MaxBytes + 65536)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "S5693:Limit the content length of HTTP requests", Justification = "Invoice files of up to 10 MiB are accepted; the request stays limited just above that.")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Authenticated by the bearer supplier session, never by a cookie.")]
    public async Task<IActionResult> Submit([FromForm] SupplierInvoiceForm form, CancellationToken cancellationToken)
    {
        var input = await SupplierInvoiceForm.ReadAsync(form, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(await mediator.Send(new SubmitOwnInvoiceCommand(PortalHttpRequest.BearerToken(Request), input, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false)));
    }
}
