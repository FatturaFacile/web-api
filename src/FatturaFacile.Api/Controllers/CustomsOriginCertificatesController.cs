// <copyright file="CustomsOriginCertificatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Customs;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Customs.OriginCertificates;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The preferential origin certificates (Laravel "OriginCertificateController", module "customs").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/customs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomsOriginCertificatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CustomsSettingsController.Module;

    /// <summary>Lists the origin certificates, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("origin-certificates", Name = "customs.origin-certificates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CustomsCertificateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListCustomsCertificatesQuery(
            query.ReadText("status"),
            query.ReadText("certificate_type"),
            query.ReadGuid("invoice_id"),
            query.ReadText("search"),
            GridRequestReader.Read(Request.Query));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "customs.message.certificates_listed", "Certificates retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Issues a certificate from an invoice. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("origin-certificates", Name = "customs.origin-certificates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsCertificateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<IssueCustomsCertificateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsForwardingPayload.CertificateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.certificate_issued", "Certificate issued.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Tells what certificate can be issued for an invoice.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("origin-certificates/eligibility", Name = "customs.origin-certificates.eligibility")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsCertificateEligibilityDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Eligibility(CancellationToken cancellationToken)
    {
        var query = new GetCustomsCertificateEligibilityQuery(new QueryReader(Request.Query).ReadGuid("invoice_id"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.certificate_eligibility_loaded", "Eligibility retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a certificate with its goods lines.</summary>
    /// <param name="id">The certificate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("origin-certificates/{id:guid}", Name = "customs.origin-certificates.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsCertificateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomsCertificateQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.certificate_loaded", "Certificate retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Withdraws a valid certificate.</summary>
    /// <param name="id">The certificate.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("origin-certificates/{id:guid}/cancel", Name = "customs.origin-certificates.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsCertificateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CancelCustomsCertificateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsForwardingPayload.CancellationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.certificate_cancelled", "Certificate cancelled.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Replaces a valid certificate with a new one. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The certificate.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("origin-certificates/{id:guid}/replace", Name = "customs.origin-certificates.replace")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsCertificateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Replace(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReplaceCustomsCertificateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsForwardingPayload.ReplacementAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("customs.message.certificate_replaced", "Certificate replaced.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Prints a certificate as a bilingual PDF.</summary>
    /// <param name="id">The certificate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("origin-certificates/{id:guid}/pdf", Name = "customs.origin-certificates.pdf")]
    [ModuleAccess(Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, "application/pdf")]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pdf(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetCustomsCertificateDocumentQuery(id, new QueryReader(Request.Query).ReadText("language"));
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
