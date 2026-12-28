// <copyright file="StatutoryFinancialsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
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

/// <summary>Statutory financial statements (module "statutory_financials").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(StatutoryFinancialRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class StatutoryFinancialsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The standards, texts, fiscal years and ratios of the screens; "locale" picks the language.</summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("lookups", Name = "statutory-financials.lookups")]
    [ModuleAccess(StatutoryFinancialRoutes.Module)]
    [ProducesResponseType<ApiResponse<StatutoryLookupsDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Lookups([FromServices] IValidator<GetStatutoryLookupsQuery> validator, CancellationToken cancellationToken)
    {
        var query = new GetStatutoryLookupsQuery(new QueryReader(Request.Query).ReadText("locale"));
        await validator.ValidateAndThrowAsync(query, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Lists the dossiers; "status", "standard" and "fiscal_year_id" filter them.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers", Name = "statutory-financials.dossiers.index")]
    [ModuleAccess(StatutoryFinancialRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DossierSummaryDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var list = new ListStatutoryDossiersQuery(
            GridRequestReader.Read(Request.Query),
            query.ReadText("status"),
            query.ReadText("standard"),
            query.ReadText("fiscal_year_id"),
            query.ReadText("per_page"));
        var result = await mediator.Send(list, cancellationToken).ConfigureAwait(false);
        return result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync("listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Creates a dossier. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers", Name = "statutory-financials.dossiers.store")]
    [ModuleAccess(StatutoryFinancialRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DossierSummaryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveStatutoryDossierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await StatutoryFinancialPayload.DossierAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("saved", "The dossier was saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A dossier with its statements and notes.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers/{id:guid}", Name = "statutory-financials.dossiers.show")]
    [ModuleAccess(StatutoryFinancialRoutes.Module)]
    [ProducesResponseType<ApiResponse<DossierDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetStatutoryDossierQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a dossier that is not locked.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("dossiers/{id:guid}", Name = "statutory-financials.dossiers.update")]
    [ModuleAccess(StatutoryFinancialRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DossierSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveStatutoryDossierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await StatutoryFinancialPayload.DossierAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("saved", "The dossier was saved.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes a dossier that is not locked.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("dossiers/{id:guid}", Name = "statutory-financials.dossiers.destroy")]
    [ModuleAccess(StatutoryFinancialRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteStatutoryDossierCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("deleted", "The dossier was deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Locks, files or reopens a dossier.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers/{id:guid}/transition", Name = "statutory-financials.dossiers.transition")]
    [ModuleAccess(StatutoryFinancialRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DossierSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Transition(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<TransitionStatutoryDossierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await StatutoryFinancialPayload.TransitionAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("transitioned", "The status was changed.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Checks the dimensional thresholds; "standard" checks another scheme.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers/{id:guid}/eligibility", Name = "statutory-financials.dossiers.eligibility")]
    [ModuleAccess(StatutoryFinancialRoutes.Module)]
    [ProducesResponseType<ApiResponse<EligibilityCheckDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Eligibility(Guid id, CancellationToken cancellationToken)
    {
        var standard = new QueryReader(Request.Query).ReadText("standard");
        var result = await mediator.Send(new CheckStatutoryEligibilityQuery(id, standard), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Generates the statements from the ledger.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers/{id:guid}/generate", Name = "statutory-financials.dossiers.generate")]
    [ModuleAccess(StatutoryFinancialRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DossierDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Generate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GenerateStatutoryStatementsCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("generated", "The statements were generated.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Builds the cash flow statement by the indirect or direct method.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers/{id:guid}/cash-flow", Name = "statutory-financials.dossiers.cash-flow")]
    [ModuleAccess(StatutoryFinancialRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DossierDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> CashFlow(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<GenerateStatutoryCashFlowCommand> validator, CancellationToken cancellationToken)
    {
        var command = await StatutoryFinancialPayload.CashFlowAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("cashFlowGenerated", "The cash flow statement was generated.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The notes of a dossier; empty before they are populated.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("dossiers/{id:guid}/notes", Name = "statutory-financials.dossiers.notes")]
    [ModuleAccess(StatutoryFinancialRoutes.Module)]
    [ProducesResponseType<ApiResponse<NotesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Notes(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetStatutoryNotesQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes tables and texts of the notes.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("dossiers/{id:guid}/notes", Name = "statutory-financials.dossiers.notes.update")]
    [ModuleAccess(StatutoryFinancialRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NotesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> UpdateNotes(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateStatutoryNotesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await StatutoryFinancialPayload.NotesAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("saved", "The notes were saved.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Fills the notes from the subledgers.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("dossiers/{id:guid}/notes/populate", Name = "statutory-financials.dossiers.notes.populate")]
    [ModuleAccess(StatutoryFinancialRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NotesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Populate(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PopulateStatutoryNotesCommand> validator, CancellationToken cancellationToken)
    {
        var command = await StatutoryFinancialPayload.PopulateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("populated", "The notes were populated.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(StatutoryFinancialRoutes.Messages + key, fallback, cancellationToken);
}
