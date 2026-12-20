// <copyright file="OcrCaptureController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.OcrExtraction;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.OcrExtraction;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>The capture of documents with the camera of a device.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ocr-inbox/capture")]
[Produces("application/json")]
[RequireTenantContext]
[EnableRateLimiting(RateLimitingSettings.OcrCapturePolicy)]
public sealed class OcrCaptureController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Files a picture (file: jpg, jpeg, png, webp or pdf) or the pictures of up to 20 pages (pages[]: jpg, jpeg or png, joined into one PDF file)
    /// and reads them. Sending the same client_reference again returns the job that exists. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="upload">The uploaded file.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("", Name = "ocr-inbox.capture")]
    [ModuleAccess("ocr_capture", ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<OcrJobDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Capture([FromForm(Name = "file")] IFormFile? upload, [FromServices] IValidator<CaptureOcrDocumentCommand> validator, CancellationToken cancellationToken)
    {
        _ = upload;
        var form = await Request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
        var command = await OcrExtractionPayload.CaptureAsync(form, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ocr_extraction.message.captured", "Document captured.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
