// <copyright file="ProjectEvmController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProjectManagement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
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

    /// <summary>Shows the cumulative planned value, earned value and actual cost of projects by period, with the forecast of the estimate at completion.</summary>
    /// <param name="projectIds">The projects, as project_ids.</param>
    /// <param name="bracketedIds">The projects, as project_ids[].</param>
    /// <param name="granularity">The period: day, week or month.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("evm/scurve", Name = "projects.evm.scurve")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, object>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PortfolioScurve([FromQuery(Name = "project_ids")] string[]? projectIds, [FromQuery(Name = "project_ids[]")] string[]? bracketedIds, [FromQuery] string? granularity, [FromQuery] string? from, [FromQuery] string? to, CancellationToken cancellationToken)
    {
        var ids = (projectIds ?? []).Concat(bracketedIds ?? []).Where(v => !string.IsNullOrEmpty(v)).ToList();
        var result = await mediator.Send(new GetPortfolioScurveQuery(ids, granularity, from, to), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.evm_scurve", "Earned value S-curve", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Allocates the overhead pool of a cost centre to projects by a driver and recomputes their snapshots.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("evm/overhead-allocations", Name = "projects.evm.overhead-allocations")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OverheadAllocationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AllocateOverhead([FromBody] JsonElement body, [FromServices] IValidator<AllocateOverheadCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectEvmPayload.OverheadAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.overhead_allocated", "Overhead allocated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Computes the financial snapshot of a project and of its WBS nodes.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The optional body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/evm/compute", Name = "projects.evm.compute")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FinancialSnapshotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Compute(Guid id, [FromBody] JsonElement? body, [FromServices] IValidator<ComputeFinancialSnapshotCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectEvmPayload.ComputeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.evm_computed", "Financial snapshot computed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the financial snapshots of a project, latest first.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/evm/snapshots", Name = "projects.evm.snapshots")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FinancialSnapshotDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FinancialSnapshotsOf(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFinancialSnapshotsQuery(id, GridRequestReader.Read(Request.Query, PerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("prj.message.evm_financial_snapshots", "Financial snapshots", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Shows the WBS tree of a project with the figures of its latest snapshot.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/evm/wbs-breakdown", Name = "projects.evm.wbs-breakdown")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, object>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> WbsBreakdown(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetWbsBreakdownQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.evm_wbs_breakdown", "WBS cost breakdown", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows the profitability waterfall of a project: the revenue, then each cost source, down to the gross margin.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/evm/waterfall", Name = "projects.evm.waterfall")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, object>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Waterfall(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProfitabilityWaterfallQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.evm_waterfall", "Profitability waterfall", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the lines of the analytical cost ledger of a project, latest posting first.</summary>
    /// <param name="id">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/evm/ledger", Name = "projects.evm.ledger")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CostLedgerEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Ledger(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCostLedgerQuery(id, GridRequestReader.Read(Request.Query, PerPage)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("prj.message.evm_ledger", "Project cost ledger", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Sets or clears the manual estimate to complete of a project or of one of its WBS nodes and recomputes the snapshot.</summary>
    /// <param name="id">The project.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}/evm/etc", Name = "projects.evm.etc")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FinancialSnapshotDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ManualEtc(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SetManualEtcCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectEvmPayload.ManualEtcAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.evm_etc_set", "Estimate to complete saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
