// <copyright file="ItalianVatCuController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ItalianVat;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ItalianVat.Cu;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Certificazione Unica of the self-employed and the agents. Send an "Idempotency-Key" header to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ItalianVatModule.Route + "/cu")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ItalianVatCuController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the certifications of a year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certifications.</returns>
    [HttpGet("{year:int:range(1,9999)}", Name = "italian-vat.cu.index")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItalianVatCuDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(int year, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListItalianVatCuQuery(year), cancellationToken).ConfigureAwait(false)));

    /// <summary>Builds the certifications of a year from the withholding register.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The certifications with their validation errors.</returns>
    [HttpPost("{year:int:range(1,9999)}/build", Name = "italian-vat.cu.build")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItalianVatCuDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Build(int year, CancellationToken cancellationToken) =>
        SendAsync(new BuildItalianVatCuCommand(year), "italian_vat.messages.cu_built", "Certifications built", cancellationToken);

    /// <summary>Issues the certifications of a year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The issued certifications.</returns>
    [HttpPost("{year:int:range(1,9999)}/issue", Name = "italian-vat.cu.issue")]
    [ModuleAccess(ItalianVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItalianVatCuDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Issue(int year, CancellationToken cancellationToken) =>
        SendAsync(new IssueItalianVatCuCommand(year), "italian_vat.messages.cu_issued", "Certifications issued", cancellationToken);

    /// <summary>Checks whether the telematic file can be produced.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The errors that stop the export.</returns>
    [HttpGet("{year:int:range(1,9999)}/validation", Name = "italian-vat.cu.validation")]
    [ModuleAccess(ItalianVatModule.Code)]
    [ProducesResponseType<ApiResponse<ItalianVatCuValidationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Validation(int year, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ValidateItalianVatCuQuery(year), cancellationToken).ConfigureAwait(false)));

    /// <summary>Downloads the telematic file (records of 1900 characters).</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{year:int:range(1,9999)}/file", Name = "italian-vat.cu.file")]
    [ModuleAccess(ItalianVatModule.Code)]
    [Produces("text/plain", "application/problem+json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Download(int year, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadItalianVatCuFileQuery(year), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Downloads the certification of a recipient as PDF.</summary>
    /// <param name="id">The certification.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("certifications/{id:guid}/pdf", Name = "italian-vat.cu.pdf")]
    [ModuleAccess(ItalianVatModule.Code)]
    [Produces("application/pdf", "application/problem+json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Pdf(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadItalianVatCuPdfQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private async Task<IActionResult> SendAsync(IRequest<IReadOnlyList<ItalianVatCuDto>> command, string key, string fallback, CancellationToken cancellationToken)
    {
        var certifications = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(certifications, message));
    }
}
