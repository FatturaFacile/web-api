// <copyright file="ProjectEvmController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Earned value of a project, module "projects".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/projects")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProjectEvmController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "projects";
    private const int PerPage = 15;

    /// <summary>Rolls the costs up and recomputes the earned value; the figures are kept as the snapshot of the day.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/recalculate-evm", Name = "projects.recalculate-evm")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FinancialSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Recalculate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecalculateEvmCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.evm_recalculated", "Earned value recalculated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the earned value snapshots of a project, latest first.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/evm-snapshots", Name = "projects.evm-snapshots")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EvmSnapshotDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Snapshots(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEvmSnapshotsQuery(id, GridRequestReader.Read(Request.Query, PerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("prj.message.evm_snapshots", "Earned value snapshots", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }
}
