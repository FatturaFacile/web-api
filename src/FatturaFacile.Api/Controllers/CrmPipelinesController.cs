// <copyright file="CrmPipelinesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Opportunities;
using FatturaFacile.Application.Crm.Pipelines;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Sales pipelines, their stages, the loss reasons and the sales board.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmPipelinesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";

    /// <summary>Lists the pipelines.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("pipelines")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListPipelines(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmPipelinesCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", "pipeline", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads a pipeline.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("pipelines/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowPipeline(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCrmPipelineQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", "pipeline", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a pipeline.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("pipelines")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StorePipeline([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmPipelineCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/pipelines/{result.Id}", result);
    }

    /// <summary>Updates a pipeline.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("pipelines/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdatePipeline(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmPipelineCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    /// <summary>Deletes a pipeline.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("pipelines/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyPipeline(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmPipelineCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Installs the standard pipelines, stages and loss reasons.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("pipelines/catalog/install")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> InstallCatalog(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new InstallCrmCatalogCommand(), cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    /// <summary>Reads the sales board of a pipeline or of the default one.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="ownerUserId">The owner user id.</param>
    /// <param name="from">The from.</param>
    /// <param name="to">The to.</param>
    /// <param name="forecastCategory">The forecast category.</param>
    /// <param name="search">The search.</param>
    /// <param name="perColumn">The per column.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("pipelines/{id}/board")]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The query string filters.")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Board(string id, [FromQuery(Name = "owner_user_id")] Guid? ownerUserId, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery(Name = "forecast_category")] string? forecastCategory, [FromQuery] string? search, [FromQuery(Name = "per_column")] int? perColumn, CancellationToken cancellationToken)
    {
        Guid? pipelineId = null;
        if (!string.Equals(id, "default", StringComparison.Ordinal))
        {
            if (!Guid.TryParse(id, out var parsed))
            {
                return NotFound();
            }

            pipelineId = parsed;
        }

        var result = await mediator.Send(
            new GetCrmSalesBoardCommand
            {
                PipelineId = pipelineId,
                OwnerUserId = ownerUserId,
                From = from,
                To = to,
                ForecastCategory = forecastCategory,
                Search = search,
                PerColumn = perColumn,
            },
            cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    /// <summary>Lists the stages.</summary>
    /// <param name="pipelineId">The pipeline id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("pipeline-stages")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListStages([FromQuery(Name = "pipeline_id")] Guid? pipelineId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmStagesQuery(pipelineId), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", "stage", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Installs the default stages.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("pipeline-stages/defaults")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> InstallDefaultStages(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new InstallDefaultCrmStagesCommand(), cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    /// <summary>Creates a stage.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("pipeline-stages")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreStage([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmStageCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/pipeline-stages/{result.Id}", result);
    }

    /// <summary>Updates a stage.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("pipeline-stages/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateStage(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmStageCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    /// <summary>Deletes a stage.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("pipeline-stages/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyStage(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmStageCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the loss reasons.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("loss-reasons")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListLossReasons(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmLossReasonsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", "loss_reason", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates a loss reason.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("loss-reasons")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreLossReason([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmLossReasonCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/loss-reasons/{result.Id}", result);
    }

    /// <summary>Updates a loss reason.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("loss-reasons/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateLossReason(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmLossReasonCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }

    /// <summary>Deletes a loss reason.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("loss-reasons/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyLossReason(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmLossReasonCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Analyses the lost deals.</summary>
    /// <param name="pipelineId">The pipeline id.</param>
    /// <param name="from">The from.</param>
    /// <param name="to">The to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("reports/loss-analysis")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> LossAnalysis([FromQuery(Name = "pipeline_id")] Guid? pipelineId, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCrmLossAnalysisQuery(pipelineId, from, to), cancellationToken).ConfigureAwait(false);
        return Ok(result);
    }
}
