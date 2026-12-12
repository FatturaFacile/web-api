// <copyright file="BillsPortfolioLifecycleController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.BillsPortfolio;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.BillsPortfolio.Attachments;
using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Application.BillsPortfolio.Effects;
using FatturaFacile.Application.BillsPortfolio.Forms;
using FatturaFacile.Application.BillsPortfolio.Protests;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The operations on one effect of the bills portfolio: scans, form, endorsement, collection, renewal and returns (Laravel
/// "EffectController" and "ProtestController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/bills-portfolio/effects/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BillsPortfolioLifecycleController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = BillsPortfolioController.Module;

    /// <summary>Stores the scan of one side (multipart "side" FRONT or BACK and "scan": pdf, png or jpg up to 10 MB).</summary>
    /// <param name="id">The effect.</param>
    /// <param name="side">The side.</param>
    /// <param name="scan">The file.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the stored scan.</returns>
    [HttpPost("scans", Name = "portfolio.effects.scan")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<AttachmentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> UploadScan(Guid id, [FromForm(Name = "side")] string? side, [FromForm(Name = "scan")] IFormFile? scan, [FromServices] IValidator<UploadEffectScanCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioPayload.UploadScanAsync(id, side, scan, validator, cancellationToken).ConfigureAwait(false);
        var stored = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await TranslateAsync("scan_saved", "The scan was stored.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(stored, message));
    }

    /// <summary>Downloads a scan.</summary>
    /// <param name="id">The effect.</param>
    /// <param name="scanId">The scan.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("scans/{scanId:guid}", Name = "portfolio.effects.scan.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, Guid scanId, CancellationToken cancellationToken) =>
        Attachment(await mediator.Send(new DownloadEffectScanQuery(id, scanId), cancellationToken).ConfigureAwait(false));

    /// <summary>Prints the form of a bill as a PDF.</summary>
    /// <param name="id">The effect.</param>
    /// <param name="language">it (default), de, fr or en.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("form", Name = "portfolio.effects.form")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Form(Guid id, [FromQuery(Name = "language")] string? language, CancellationToken cancellationToken) =>
        Attachment(await mediator.Send(new GetEffectFormQuery(id, language), cancellationToken).ConfigureAwait(false));

    /// <summary>Endorses a receivable effect to a supplier. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The effect.</param>
    /// <param name="body">The endorsement.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The endorsed effect.</returns>
    [HttpPost("endorse", Name = "portfolio.effects.endorse")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EffectDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Endorse(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<EndorseEffectCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioPayload.EndorseAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var effect = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(effect, await TranslateAsync("effect_endorsed", "The effect was endorsed to the supplier.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Collects a receivable effect or pays a payable bill. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The effect.</param>
    /// <param name="body">The collection.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The closed effect.</returns>
    [HttpPost("settle", Name = "portfolio.effects.settle")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EffectDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Settle(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SettleEffectCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioPayload.SettleAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var effect = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(effect, await TranslateAsync("effect_settled", "The effect was closed.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Computes the figures of a renewal without changing anything.</summary>
    /// <param name="id">The effect.</param>
    /// <param name="body">The terms.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    [HttpPost("renewal-preview", Name = "portfolio.effects.renewal-preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RenewalFiguresDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RenewalPreview(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RenewEffectCommand> validator, CancellationToken cancellationToken)
    {
        var terms = await BillsPortfolioPayload.RenewAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var figures = await mediator.Send(new PreviewRenewalQuery(terms), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(figures, await TranslateAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Renews a bill in whole or in part. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The effect.</param>
    /// <param name="body">The terms.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the renewed and the new effect.</returns>
    [HttpPost("renew", Name = "portfolio.effects.renew")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RenewalResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Renew(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RenewEffectCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioPayload.RenewAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await TranslateAsync("effect_renewed", "The effect was renewed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Computes what a recall, unpaid return or protest would do, without changing anything.</summary>
    /// <param name="id">The effect.</param>
    /// <param name="body">The return.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The preview.</returns>
    [HttpPost("return-preview", Name = "portfolio.effects.return-preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReturnPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ReturnPreview(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RegisterReturnCommand> validator, CancellationToken cancellationToken)
    {
        var request = await BillsPortfolioPayload.ReturnAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var preview = await mediator.Send(new PreviewReturnQuery(request), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(preview, await TranslateAsync("previewed", "Preview calculated: nothing was changed.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Registers a recall, unpaid return or protest. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The effect.</param>
    /// <param name="body">The return.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the protest case.</returns>
    [HttpPost("return", Name = "portfolio.effects.return")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DossierDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Return(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<RegisterReturnCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BillsPortfolioPayload.ReturnAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var dossier = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await TranslateAsync("dossier_registered", "The case was registered.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(dossier, message));
    }

    private FileContentResult Attachment(ScanFile file)
    {
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private Task<string> TranslateAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("bills_portfolio.messages." + key, fallback, cancellationToken);
}
