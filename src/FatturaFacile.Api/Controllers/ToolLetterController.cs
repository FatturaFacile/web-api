// <copyright file="ToolLetterController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Tools;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Tools.Letters;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The business letter of the "Tools" section. Requests to check and print hold personal details and are kept out of the
/// idempotency store.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ToolsRoutes.Root + "/commercial-letter")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ToolLetterController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string PdfType = "application/pdf";

    /// <summary>Gets the default formulas and the templates of a letter language.</summary>
    /// <param name="language">The language: "it", "de", "fr" or "en".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The catalog.</returns>
    [HttpGet("templates", Name = "tools.commercial-letter.templates")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<ApiResponse<LetterCatalogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Templates([FromQuery] string? language, CancellationToken cancellationToken)
    {
        var catalog = await mediator.Send(new GetLetterCatalogQuery(language), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tools.messages.templates_loaded", "Templates loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(catalog, message));
    }

    /// <summary>Checks a letter.</summary>
    /// <param name="input">What was entered.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What is missing or wrong, and the file name.</returns>
    [HttpPost("calculate", Name = "tools.commercial-letter.calculate")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<ApiResponse<LetterDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Calculate([FromBody] LetterInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CalculateLetterQuery(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tools.messages.calculated", "Calculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Prints a letter.</summary>
    /// <param name="input">What was entered.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpPost("pdf", Name = "tools.commercial-letter.pdf")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, PdfType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Pdf([FromBody] LetterInput input, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportLetterQuery(input), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
