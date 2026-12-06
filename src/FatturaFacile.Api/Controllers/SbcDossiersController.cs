// <copyright file="SbcDossiersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SalesBoundedContext;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.BoundedContext.Dossiers;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Customer 360 dossiers (Laravel "Customer360DossierController"), module "sales_bounded_context". Every list uses the grid protocol and every record belongs to the active tenant.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales-bounded-context")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SbcDossiersController(ISender mediator, ResourceMessages messages) : SbcControllerBase(mediator, messages)
{
    /// <summary>
    /// Lists the customer dossier records of the active tenant with the grid protocol.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("dossiers", Name = "sales-bounded-context.dossiers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SbcCustomerDossierDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> DossiersIndex(CancellationToken cancellationToken) =>
        ListAsync<SbcCustomerDossierDto>("sbc_dossier", cancellationToken);

    /// <summary>
    /// Registers a customer 360 dossier ("POST /api/v1/sales-bounded-context/dossiers"). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created record.</returns>
    [HttpPost("dossiers", Name = "sales-bounded-context.dossiers.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SbcCustomerDossierDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DossiersStore([FromBody] JsonElement body, [FromServices] IValidator<UpsertCustomerDossierCommand> validator, CancellationToken cancellationToken)
    {
        var command = await UpsertCustomerDossierPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await Mediator.Send(command, cancellationToken).ConfigureAwait(false), "sbc_dossier", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Gets the customer 360 summary of a dossier: the dossier with its subsidiaries and the counts and totals of everything linked
    /// to it (404 for a dossier of another tenant).
    /// </summary>
    /// <param name="id">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary.</returns>
    [HttpGet("dossiers/{id:guid}/summary", Name = "sales-bounded-context.dossiers.summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SbcCustomerDossierSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DossiersSummary(Guid id, CancellationToken cancellationToken)
    {
        var summary = await Mediator.Send(new GetCustomerDossierSummaryQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, await Messages.ForResourceAsync("retrieved", "sbc_dossier", cancellationToken).ConfigureAwait(false)));
    }
}
