// <copyright file="SettingsBranchesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Inventory.Warehouses;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The operational locations of the settings screen (Laravel "SettingsController::branches"), which are the warehouses of the
/// tenant and not the company branches of "api/v1/branches". No module guards the list.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[Authorize]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/branches")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SettingsBranchesController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// The message of the list, an English literal in Laravel.
    /// </summary>
    public const string ListMessage = "Branches and operational locations";

    /// <summary>
    /// Lists the warehouses by name with the grid protocol (up to 200 rows per page).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "settings.branches")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<WarehouseDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListWarehousesQuery(GridRequestReader.Read(Request.Query, defaultPerPage: 200)), cancellationToken).ConfigureAwait(false);
        return Ok(result.IsValues ? ApiResponse.Values(result.Values!) : ApiResponse.Paged(result.Page!, ListMessage));
    }
}
