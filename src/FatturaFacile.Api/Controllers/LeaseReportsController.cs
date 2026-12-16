// <copyright file="LeaseReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.LeaseAccounting.Reports;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The disclosure reports of the leases, module "leases".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/leases/reports")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LeaseReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "leases";

    /// <summary>Maturity analysis of the lease liabilities at as_of (default today), one section per currency.</summary>
    /// <param name="asOf">The date of the analysis.</param>
    /// <param name="currency">The currency.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("maturity", Name = "leases.reports.maturity")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<LeaseMaturityReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Maturity([FromQuery(Name = "as_of")] string? asOf, [FromQuery] string? currency, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new LeaseMaturityQuery(string.IsNullOrWhiteSpace(asOf) ? null : asOf, string.IsNullOrWhiteSpace(currency) ? null : currency), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("leasesApi.message.maturity", "Lease maturity analysis", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
