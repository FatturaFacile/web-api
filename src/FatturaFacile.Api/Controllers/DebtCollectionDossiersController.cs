// <copyright file="DebtCollectionDossiersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DebtCollection;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DebtCollection.Dossiers;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The Swiss enforcement dossiers (Betreibungsbegehren): generate, read, download the request and the bundle, and submit. Module "debt_collection".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/debt-collection/dossiers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DebtCollectionDossiersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = DebtCollectionPoliciesController.Module;

    /// <summary>Lists the dossiers, newest first. Query filter: customer_id.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of dossiers, or the distinct values of a column.</returns>
    [HttpGet(Name = "debt-collection.dossiers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DossierDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = DebtLegalPayload.Dossiers(GridRequestReader.Read(Request.Query), Request.Query);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("debt_collection.messages.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Generates the Betreibung dossier of a Swiss customer in one step: the claim with its default interest, the competent enforcement
    /// office, the chronology and the bundle. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier.</returns>
    [HttpPost(Name = "debt-collection.dossiers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DossierDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<GenerateDossierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DebtLegalPayload.DossierAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("debt_collection.messages.dossier_generated", "The dossier was generated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a dossier.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier with its office and totals.</returns>
    [HttpGet("{id:guid}", Name = "debt-collection.dossiers.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDossierQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("debt_collection.messages.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the Betreibungsbegehren as a PDF in the language of the dossier.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("{id:guid}/pdf", Name = "debt-collection.dossiers.pdf")]
    [ModuleAccess(Module)]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pdf(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetDossierPdfQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Downloads the dossier bundle: the request, the dunning notices and a manifest.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The zip.</returns>
    [HttpGet("{id:guid}/bundle", Name = "debt-collection.dossiers.bundle")]
    [ModuleAccess(Module)]
    [Produces("application/zip")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Bundle(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetDossierBundleQuery(id), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Hands a generated dossier to the enforcement office and marks it submitted.</summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The submitted dossier.</returns>
    [HttpPost("{id:guid}/submit", Name = "debt-collection.dossiers.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DossierDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubmitDossierCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("debt_collection.messages.dossier_submitted", "The dossier was submitted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
