// <copyright file="TransferPricingDossiersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The benefit test dossiers and country files (module "transfer_pricing").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(TransferPricingRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TransferPricingDossiersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that exports dossiers: owners, administrators, accountants and the grant "tp_country_file.export".</summary>
    public const string ExportModule = "transfer_pricing_export";

    /// <summary>Lists the dossiers; "fiscal_year" and "status" filter them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers", Name = "transfer-pricing.dossiers.index")]
    [ModuleAccess(TransferPricingRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DossierDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var list = new ListDossiersQuery(GridRequestReader.Read(Request.Query), query.ReadInt("fiscal_year"), query.ReadText("status"));
        var result = await mediator.Send(list, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await MessageAsync("listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>The dossier of a fiscal year, built without storing it.</summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers/fiscal-year/{year:int}", Name = "transfer-pricing.dossiers.fiscal-year")]
    [ModuleAccess(TransferPricingRoutes.Module)]
    [ProducesResponseType<ApiResponse<DossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> FiscalYear(int year, CancellationToken cancellationToken) =>
        await ReadAsync(await mediator.Send(new PreviewFiscalYearDossierQuery(year), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Builds and stores the dossier of a fiscal year. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="year">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers/fiscal-year/{year:int}/generate", Name = "transfer-pricing.dossiers.generate")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Generate(int year, CancellationToken cancellationToken) =>
        await GeneratedAsync(await mediator.Send(new GenerateFiscalYearDossierCommand(year), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>A dossier.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers/{id:guid}", Name = "transfer-pricing.dossiers.show")]
    [ModuleAccess(TransferPricingRoutes.Module)]
    [ProducesResponseType<ApiResponse<DossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        await ReadAsync(await mediator.Send(new GetDossierQuery(id), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Exports a dossier; "format" is pdf (default), csv, xlsx or json and "section" is all (default), it, ch or schedule.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("dossiers/{id:guid}/export", Name = "transfer-pricing.dossiers.export")]
    [ModuleAccess(ExportModule)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(Guid id, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var file = await mediator.Send(new ExportDossierQuery(id, query.ReadText("format"), query.ReadText("section")), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "private, no-store";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Records the verification of a dossier.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers/{id:guid}/verify", Name = "transfer-pricing.dossiers.verify")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Verify(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<VerifyDossierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TransferPricingDossierPayload.VerifyAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("dossier_verified", "The dossier was verified.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The dossier of a run.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{id:guid}/dossier", Name = "transfer-pricing.runs.dossier")]
    [ModuleAccess(TransferPricingRoutes.Module)]
    [ProducesResponseType<ApiResponse<DossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RunDossier(Guid id, CancellationToken cancellationToken) =>
        await ReadAsync(await mediator.Send(new GetRunDossierQuery(id), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Builds and stores the dossier of a run. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("runs/{id:guid}/dossier/generate", Name = "transfer-pricing.runs.dossier.generate")]
    [ModuleAccess(TransferPricingRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> GenerateForRun(Guid id, CancellationToken cancellationToken) =>
        await GeneratedAsync(await mediator.Send(new GenerateRunDossierCommand(id), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    private async Task<IActionResult> ReadAsync(DossierDto dossier, CancellationToken cancellationToken)
    {
        var message = await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dossier, message));
    }

    private async Task<IActionResult> GeneratedAsync(DossierDto dossier, CancellationToken cancellationToken)
    {
        var message = await MessageAsync("dossier_generated", "The dossier was generated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dossier, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("transferPricing.message." + key, fallback, cancellationToken);
}
