// <copyright file="CustomsTradeComplianceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Customs;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Customs;
using FatturaFacile.Application.Customs.Documents;
using FatturaFacile.Application.Customs.TradeCompliance;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The foreign trade hub: dashboard, MRN, invoice links, proof of export and the customs documents (Laravel
/// "TradeComplianceController", module "customs").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/customs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CustomsTradeComplianceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = CustomsSettingsController.Module;
    private const string ById = "declarations/{id:guid}";

    /// <summary>Gets the foreign trade dashboard.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("trade-compliance/dashboard", Name = "customs.trade-compliance.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsTradeDashboardDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomsTradeDashboardQuery(), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "customs.message.trade_dashboard_loaded", "Foreign trade dashboard retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records the movement reference number of a declaration.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(ById + "/mrn", Name = "customs.declarations.mrn")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AssignMrn(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AssignCustomsMrnCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsPayload.MrnAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "customs.message.mrn_assigned", "MRN recorded.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Links invoices to a declaration.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(ById + "/invoices", Name = "customs.declarations.invoices.link")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LinkInvoices(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<LinkCustomsInvoicesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CustomsPayload.InvoicesAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "customs.message.invoices_linked", "Invoices linked.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Links the invoices whose number is a reference of the declaration.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(ById + "/invoices/auto-link", Name = "customs.declarations.invoices.auto-link")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsAutoLinkDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AutoLinkInvoices(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AutoLinkCustomsInvoicesCommand(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "customs.message.invoices_linked", "Invoices linked.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the proof of export of a declaration.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(ById + "/export-proof", Name = "customs.declarations.export-proof")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CustomsExportProofDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ExportProof(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCustomsExportProofQuery(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "customs.message.export_proof_loaded", "Proof of export retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records that the transit of a declaration was discharged.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(ById + "/transit-discharge", Name = "customs.declarations.transit-discharge")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CustomsDeclarationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DischargeTransit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DischargeCustomsTransitCommand(id), cancellationToken).ConfigureAwait(false);
        return await OkAsync(result, "customs.message.transit_discharged", "Transit discharged.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads the commercial or pro-forma invoice for customs.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="language">The language pair: it_en, it_de or it_fr.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet(ById + "/pro-forma", Name = "customs.declarations.pro-forma")]
    [ModuleAccess(Module)]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> ProForma(Guid id, [FromQuery] string? language, CancellationToken cancellationToken) =>
        DocumentAsync(id, CustomsDocumentKinds.ProForma, language, cancellationToken);

    /// <summary>Downloads the packing list.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="language">The language pair: it_en, it_de or it_fr.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet(ById + "/packing-list", Name = "customs.declarations.packing-list")]
    [ModuleAccess(Module)]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> PackingList(Guid id, [FromQuery] string? language, CancellationToken cancellationToken) =>
        DocumentAsync(id, CustomsDocumentKinds.PackingList, language, cancellationToken);

    /// <summary>Downloads the T1 or T2 transit tracking sheet.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="language">The language pair: it_en, it_de or it_fr.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet(ById + "/transit-sheet", Name = "customs.declarations.transit-sheet")]
    [ModuleAccess(Module)]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> TransitSheet(Guid id, [FromQuery] string? language, CancellationToken cancellationToken) =>
        DocumentAsync(id, CustomsDocumentKinds.TransitSheet, language, cancellationToken);

    private async Task<IActionResult> DocumentAsync(Guid id, string kind, string? language, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetCustomsDocumentQuery(id, kind, language), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private async Task<IActionResult> OkAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
