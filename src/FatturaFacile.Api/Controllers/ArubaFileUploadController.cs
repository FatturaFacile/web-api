// <copyright file="ArubaFileUploadController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.ArubaEInvoicing;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Hands invoice files that were made elsewhere to Aruba.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/aruba/uploads")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ArubaFileUploadController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = SalesOrdersController.Module;

    /// <summary>Sends a signed or unsigned invoice file to the SDI through Aruba. With dry_run the file is only checked. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="kind">"signed" or "unsigned".</param>
    /// <param name="file">The uploaded file.</param>
    /// <param name="form">The form fields: dry_run, skip_extra_schema, sender_vat and queue, all optional.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{kind}", Name = "aruba.uploads.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<ArubaTransmissionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType<ApiResponse<ArubaPreflightDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Store(
        string kind,
        [FromForm(Name = "file")] IFormFile? file,
        IFormCollection form,
        [FromServices] IValidator<UploadArubaInvoiceCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await ArubaPayload.UploadAsync(kind, file, form, Request.Query, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        if (result.Transmission is null)
        {
            var checkedMessage = await messages.TranslateAsync("aruba.message.upload_checked", "Invoice file checked, nothing was sent.", cancellationToken).ConfigureAwait(false);
            return Ok(ApiResponse.Success(result.Preflight, checkedMessage));
        }

        var message = await messages.TranslateAsync("aruba.message.upload_stored", "Invoice file sent to Aruba.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result.Transmission, message));
    }

    /// <summary>Checks an invoice file the way the upload does, without sending it. A file with problems is a 200 with the problems.</summary>
    /// <param name="kind">"signed" or "unsigned".</param>
    /// <param name="file">The uploaded file.</param>
    /// <param name="form">The form fields: skip_extra_schema and sender_vat, optional.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{kind}/preflight", Name = "aruba.uploads.preflight")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<ArubaPreflightDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Preflight(
        string kind,
        [FromForm(Name = "file")] IFormFile? file,
        IFormCollection form,
        [FromServices] IValidator<PreflightArubaUploadQuery> validator,
        CancellationToken cancellationToken)
    {
        var query = await ArubaPayload.PreflightAsync(kind, file, form, Request.Query, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = result.Valid
            ? await messages.TranslateAsync("aruba.message.preflight_ok", "The file is ready to be sent.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("aruba.message.preflight_failed", "The file has problems.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
