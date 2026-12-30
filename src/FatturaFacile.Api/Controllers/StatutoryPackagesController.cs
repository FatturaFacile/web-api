// <copyright file="StatutoryPackagesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.StatutoryFinancials;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.StatutoryFinancials;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Preview, indicators and deposit package of the statutory dossiers (module "statutory_financials").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(StatutoryFinancialRoutes.Root + "/dossiers/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class StatutoryPackagesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The ministerial style preview with an excerpt of the XBRL instance.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("preview", Name = "statutory-financials.statements.preview")]
    [ModuleAccess(StatutoryFinancialRoutes.Module)]
    [ProducesResponseType<ApiResponse<PreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetStatutoryPreviewQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The ratios and crisis indicators.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("indicators", Name = "statutory-financials.indicators.show")]
    [ModuleAccess(StatutoryFinancialRoutes.Module)]
    [ProducesResponseType<ApiResponse<IndicatorsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Indicators(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetStatutoryIndicatorsQuery(id, new WhatIf()), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Simulates the indicators without storing anything.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator of the parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("indicators/simulate", Name = "statutory-financials.indicators.simulate")]
    [ModuleAccess(StatutoryFinancialRoutes.Module)]
    [ProducesResponseType<ApiResponse<IndicatorsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Simulate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<WhatIf> validator, CancellationToken cancellationToken)
    {
        var whatIf = await StatutoryPackagePayload.WhatIfAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new GetStatutoryIndicatorsQuery(id, whatIf), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Computes the indicators and keeps them in the deposit package.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator of the parameters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("indicators", Name = "statutory-financials.indicators.compute")]
    [ModuleAccess(StatutoryFinancialRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IndicatorsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Compute(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<WhatIf> validator, CancellationToken cancellationToken)
    {
        var whatIf = await StatutoryPackagePayload.WhatIfAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new ComputeStatutoryIndicatorsCommand(id, whatIf), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("indicatorsSaved", "The indicators were saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The deposit package with its documents.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("package", Name = "statutory-financials.package.show")]
    [ModuleAccess(StatutoryFinancialRoutes.Module)]
    [ProducesResponseType<ApiResponse<PackageBundleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Package(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetStatutoryPackageQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await LoadedAsync(cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Validates and stores the XBRL instance.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("xbrl/export", Name = "statutory-financials.package.xbrl")]
    [ModuleAccess(StatutoryFinancialRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StatutoryPackageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> ExportXbrl(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportStatutoryXbrlCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("exported", "The XBRL instance was exported.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Writes the deposit documents. They are ordinary PDF files: no PDF/A conformance is claimed.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("pdfa", Name = "statutory-financials.package.pdfa")]
    [ModuleAccess(StatutoryFinancialRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PackageBundleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> PdfA(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<GenerateStatutoryDocumentsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await StatutoryPackagePayload.DocumentsAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("pdfaGenerated", "The documents were generated.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Verifies the stored file of a document against its recorded hash.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="artifactId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("artifacts/{artifactId:guid}/verify", Name = "statutory-financials.package.verify")]
    [ModuleAccess(StatutoryFinancialRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StatutoryArtifactDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Verify(Guid id, Guid artifactId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new VerifyStatutoryArtifactCommand(id, artifactId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("verified", "The document was verified.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Downloads a document.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="artifactId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("artifacts/{artifactId:guid}/download", Name = "statutory-financials.package.download")]
    [ModuleAccess(StatutoryFinancialRoutes.Module)]
    [Produces("application/pdf", "application/xml")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Download(Guid id, Guid artifactId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadStatutoryArtifactQuery(id, artifactId), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.MimeType, file.FileName);
    }

    private Task<string> LoadedAsync(CancellationToken cancellationToken) => MessageAsync("loaded", "Data retrieved successfully.", cancellationToken);

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(StatutoryFinancialRoutes.Messages + key, fallback, cancellationToken);
}
