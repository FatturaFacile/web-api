// <copyright file="DataMigrationJobsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DataMigration;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.DataMigration;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The migration jobs: upload, mapping, dry run, import and rollback.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(DataMigrationRoutes.Root + "/jobs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DataMigrationJobsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const long MaxUploadBytes = 11 * 1024 * 1024;

    /// <summary>Lists the jobs, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet(Name = "listMigrationJobs")]
    [ModuleAccess(DataMigrationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MigrationJobDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListMigrationJobsQuery(
            GridRequestReader.Read(Request.Query),
            query.ReadText("status"),
            query.ReadText("source_system"),
            query.ReadGuid("legal_entity_id"));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("data_migration.messages.jobs_listed", "Migration jobs loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Uploads a file of another system and proposes the column mapping.</summary>
    /// <param name="file">The CSV, TXT, XLSX, XML or ZIP file, at most 10 MB.</param>
    /// <param name="sourceSystem">The source system.</param>
    /// <param name="legalEntityId">The company; it must be the active one.</param>
    /// <param name="templateId">The mapping template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new job.</returns>
    [HttpPost(Name = "createMigrationJob")]
    [ModuleAccess(DataMigrationRoutes.Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(MaxUploadBytes)]
    [ProducesResponseType<ApiResponse<MigrationJobDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create(
        IFormFile? file,
        [FromForm(Name = "source_system")] string? sourceSystem,
        [FromForm(Name = "legal_entity_id")] Guid? legalEntityId,
        [FromForm(Name = "template_id")] Guid? templateId,
        CancellationToken cancellationToken)
    {
        var form = await Request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
        List<string> targets = [.. form["target_entities[]"].Concat(form["target_entities"]).OfType<string>()];
        byte[]? content = null;
        if (file is not null)
        {
            var buffer = new MemoryStream();
            await using (buffer.ConfigureAwait(false))
            {
                await file.CopyToAsync(buffer, cancellationToken).ConfigureAwait(false);
                content = buffer.ToArray();
            }
        }

        var command = new CreateMigrationJobCommand(sourceSystem, targets, legalEntityId, templateId, file?.FileName, content);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_migration.messages.job_created", "File uploaded and analysed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets one job.</summary>
    /// <param name="id">The job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored job.</returns>
    [HttpGet("{id:guid}", Name = "getMigrationJob")]
    [ModuleAccess(DataMigrationRoutes.Module)]
    [ProducesResponseType<ApiResponse<MigrationJobDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMigrationJobQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_migration.messages.job_loaded", "Migration job loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Maps the columns again.</summary>
    /// <param name="id">The job.</param>
    /// <param name="input">The template and overrides.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored job.</returns>
    [HttpPost("{id:guid}/auto-map", Name = "autoMapMigrationJob")]
    [ModuleAccess(DataMigrationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MigrationJobDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> AutoMap(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] MigrationAutoMapInput? input,
        CancellationToken cancellationToken)
    {
        var command = new AutoMapMigrationJobCommand(id, input?.TemplateId, input?.MappingsByEntity, input?.ValueTransformations);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_migration.messages.mapped", "Columns mapped.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Checks every row without writing business records.</summary>
    /// <param name="id">The job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The job and summary.</returns>
    [HttpPost("{id:guid}/dry-run", Name = "dryRunMigrationJob")]
    [ModuleAccess(DataMigrationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MigrationDryRunDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DryRun(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DryRunMigrationJobCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_migration.messages.dry_run_completed", "Dry run completed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the problems and rows of a job.</summary>
    /// <param name="id">The job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpGet("{id:guid}/dry-run-report", Name = "getMigrationDryRunReport")]
    [ModuleAccess(DataMigrationRoutes.Module)]
    [ProducesResponseType<ApiResponse<MigrationDryRunReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DryRunReport(Guid id, CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new GetMigrationDryRunReportQuery(id, query.ReadText("entity_type"), IsTrue(query.ReadText("unresolved_only")));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_migration.messages.report_loaded", "Dry run report loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Imports every row, all or nothing.</summary>
    /// <param name="id">The job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("{id:guid}/commit", Name = "commitMigrationJob")]
    [ModuleAccess(DataMigrationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MigrationCommitDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Commit(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CommitMigrationJobCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_migration.messages.committed", "Data imported.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes the records of an import.</summary>
    /// <param name="id">The job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("{id:guid}/rollback", Name = "rollbackMigrationJob")]
    [ModuleAccess(DataMigrationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MigrationRollbackDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Rollback(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RollbackMigrationJobCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_migration.messages.rolled_back", "Import rolled back.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Corrects values of a staged row.</summary>
    /// <param name="id">The job.</param>
    /// <param name="rowId">The row.</param>
    /// <param name="input">The new values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The corrected row.</returns>
    [HttpPatch("{id:guid}/staging-rows/{rowId:guid}", Name = "updateMigrationStagingRow")]
    [ModuleAccess(DataMigrationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MigrationStagingRowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> UpdateRow(Guid id, Guid rowId, [FromBody] MigrationRowInput? input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PatchMigrationStagingRowCommand(id, rowId, input?.Values), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_migration.messages.row_updated", "Row updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private static bool IsTrue(string? value) => string.Equals(value, "1", StringComparison.Ordinal) || string.Equals(value, "true", StringComparison.Ordinal);
}
