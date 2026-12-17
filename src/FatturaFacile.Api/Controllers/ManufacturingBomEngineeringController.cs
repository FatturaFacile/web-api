// <copyright file="ManufacturingBomEngineeringController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProductionMasterData;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProductionMasterData.BomEngineering;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Multi-level BOM management, module "manufacturing".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/manufacturing/boms")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ManufacturingBomEngineeringController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "manufacturing";

    /// <summary>Creates a draft, or revises a released revision through an engineering change.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("revisions", Name = "manufacturing.boms.revisions")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BomRevisionResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Revisions([FromBody] JsonElement body, [FromServices] IValidator<ReviseBomWithChangeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BomEngineeringPayload.RevisionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.bom_saved", "Bill of materials saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Replaces a component across the released BOMs.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("mass-replace", Name = "manufacturing.boms.mass_replace")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MassReplaceResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MassReplace([FromBody] JsonElement body, [FromServices] IValidator<MassReplaceComponentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BomEngineeringPayload.ReplacementAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.mass_replace", "Component replacement", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Checks, and optionally commits, imported rows.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("import", Name = "manufacturing.boms.import")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BomImportResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<BomImportResultDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Import([FromBody] JsonElement body, [FromServices] IValidator<ImportBomCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BomEngineeringPayload.ImportAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        if (result.Bom is not null)
        {
            var saved = await messages.TranslateAsync("manufacturingApi.message.bom_saved", "Bill of materials saved", cancellationToken).ConfigureAwait(false);
            return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, saved));
        }

        if (command.DryRun.Value == false)
        {
            var invalid = await messages.TranslateAsync("manufacturingApi.message.import_invalid", "The import has invalid rows.", cancellationToken).ConfigureAwait(false);
            var problem = new ProblemDetails { Status = StatusCodes.Status422UnprocessableEntity, Title = invalid };
            problem.Extensions["errors"] = new Dictionary<string, string[]>(StringComparer.Ordinal) { ["rows"] = [invalid] };
            problem.Extensions["report"] = result.Report;
            return UnprocessableEntity(problem);
        }

        var message = await messages.TranslateAsync("manufacturingApi.message.import_checked", "Import checked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Explodes a revision with waste, phantoms and lead times.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="quantity">The parent quantity.</param>
    /// <param name="date">The date of the sub level revisions.</param>
    /// <param name="multiLevel">Whether to explode all levels.</param>
    /// <param name="flattenPhantoms">Whether to flatten phantoms.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/explosion", Name = "manufacturing.boms.explosion")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BomMultiLevelExplosionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Explosion(
        Guid id,
        [FromQuery(Name = "quantity")] string? quantity,
        [FromQuery(Name = "date")] string? date,
        [FromQuery(Name = "multi_level")] string? multiLevel,
        [FromQuery(Name = "flatten_phantoms")] string? flattenPhantoms,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExplodeBomMultiLevelQuery(id, quantity, date, multiLevel, flattenPhantoms), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.explosion", "Bill of materials explosion", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Compares two revisions.</summary>
    /// <param name="id">The first revision.</param>
    /// <param name="otherId">The second revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/diff/{otherId:guid}", Name = "manufacturing.boms.diff")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BomRevisionDiffDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Diff(Guid id, Guid otherId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DiffBomsQuery(id, otherId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.bom_diff", "Revision comparison", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Replaces the co/by-products of a draft revision.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}/co-products", Name = "manufacturing.boms.co_products")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<BomCoProductsResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CoProducts(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ReplaceBomCoProductsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await BomEngineeringPayload.CoProductsAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.bom_saved", "Bill of materials saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the cost allocation.</summary>
    /// <param name="id">The revision.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/cost-allocation", Name = "manufacturing.boms.cost_allocation")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<BomCostAllocationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CostAllocation(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetBomCostAllocationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.cost_allocation", "Cost allocation", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Tests the preferential origin (EUR.1).</summary>
    /// <param name="id">The revision.</param>
    /// <param name="date">The date of the sub level revisions.</param>
    /// <param name="threshold">The admitted non-originating share.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/preferential-origin", Name = "manufacturing.boms.preferential_origin")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PreferentialOriginDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PreferentialOrigin(Guid id, [FromQuery(Name = "date")] string? date, [FromQuery(Name = "threshold_percentage")] string? threshold, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPreferentialOriginQuery(id, date, threshold), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("manufacturingApi.message.preferential_origin", "Preferential origin test", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
