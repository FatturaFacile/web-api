// <copyright file="QualityCertificatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Quality;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Quality.Certificates;
using FatturaFacile.Application.Quality.Inspections;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The files of an inspection: the evidence of its checks and its certificates.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/quality")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityCertificatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality";

    private const long UploadLimit = 11 * 1024 * 1024;

    /// <summary>Uploads the photo or document of a photo or document parameter.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="file">The file.</param>
    /// <param name="parameterId">The parameter.</param>
    /// <param name="sampleIndex">The sample.</param>
    /// <param name="note">The note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The answer with the inspection.</returns>
#pragma warning disable S5693 // Evidence of 10 MB at most, validated by the command.
    [RequestSizeLimit(UploadLimit)]
    [RequestFormLimits(MultipartBodyLengthLimit = UploadLimit)]
#pragma warning restore S5693
    [Consumes("multipart/form-data")]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    [HttpPost("inspections/{id:guid}/evidence", Name = "quality.inspections.evidence")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<InspectionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Evidence(
        Guid id,
        IFormFile? file,
        [FromForm(Name = "parameter_id")] Guid? parameterId,
        [FromForm(Name = "sample_index")] int? sampleIndex,
        [FromForm] string? note,
        CancellationToken cancellationToken)
    {
        var command = new AttachInspectionEvidenceCommand
        {
            Id = id,
            ParameterId = new(parameterId),
            SampleIndex = new(sampleIndex),
            Note = new(note),
            File = await QualityEvidencePayload.ReadFileAsync(file, cancellationToken).ConfigureAwait(false),
        };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.evidence_saved", "Evidence saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the certificates of an inspection.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certificates.</returns>
    [HttpGet("inspections/{id:guid}/certificates", Name = "quality.certificates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CertificateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCertificatesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.certificates", "Certificates", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Generates the EN 10204 2.1 or 3.1 certificate of a released inspection.</summary>
    /// <param name="id">The inspection.</param>
    /// <param name="body">Type, language and delivery note.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certificate.</returns>
    [HttpPost("inspections/{id:guid}/certificates", Name = "quality.certificates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CertificateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<GenerateCertificateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await QualityNcrPayload.CertificateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.certificate_saved", "Certificate generated", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Downloads the PDF of a certificate.</summary>
    /// <param name="id">The certificate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("certificates/{id:guid}/download", Name = "quality.certificates.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetCertificateFileQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), "application/pdf", file.FileName);
    }
}
