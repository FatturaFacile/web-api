// <copyright file="HumanResourcesFrontierController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.HumanResources.CrossBorder;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The cross-border commuters between Italy and Switzerland and the withholding parameters that apply to them
/// (Laravel "HrController", module "hr").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class HumanResourcesFrontierController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";

    /// <summary>Lists the cross-border commuters.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the commuters, by name.</returns>
    [RoleRule("hr.employees.view")]
    [HttpGet("frontalieri", Name = "hr.frontalieri")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FrontierWorkerDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Frontalieri(CancellationToken cancellationToken)
    {
        var workers = await mediator.Send(new ListFrontierWorkersQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.messages.frontalieri_retrieved", "Cross-border commuters (Frontalieri IT-CH) retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(workers, message));
    }

    /// <summary>Reads the cross-border withholding parameters of the country of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>200 with the named parameters.</returns>
    [HttpGet("withholding-taxes", Name = "hr.withholding-taxes")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, string>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> WithholdingTaxes(CancellationToken cancellationToken)
    {
        var parameters = await mediator.Send(new GetWithholdingParametersQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.messages.withholding_retrieved", "Withholding tax rates and cross-border parameters", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(parameters, message));
    }
}
