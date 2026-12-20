// <copyright file="EsterometroDashboardController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Esterometro;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The dashboard of the esterometro module (Laravel "EsterometroDashboardController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/esterometro/dashboard")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EsterometroDashboardController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Summarizes the self-invoices: counts, totals, transmission deadlines and the breakdown by document type.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "esterometro.dashboard")]
    [ModuleAccess(EsterometroSelfInvoicesController.Module)]
    [ProducesResponseType<ApiResponse<EsterometroDashboardDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetEsterometroDashboardQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("esterometro.message.dashboard_loaded", "Esterometro dashboard retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
