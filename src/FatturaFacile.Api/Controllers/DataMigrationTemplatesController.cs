// <copyright file="DataMigrationTemplatesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DataMigration;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.DataMigration;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The wizard catalog, the mapping templates and the empty files.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(DataMigrationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DataMigrationTemplatesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Gets the source systems, entities and templates.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The catalog.</returns>
    [HttpGet("metadata", Name = "getMigrationMetadata")]
    [ModuleAccess(DataMigrationRoutes.Module)]
    [ProducesResponseType<ApiResponse<MigrationCatalogDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Metadata(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(new GetMigrationCatalogQuery(query.ReadText("source_system"), query.ReadText("entity_type")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_migration.messages.metadata_loaded", "Migration options loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the mapping templates.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The templates.</returns>
    [HttpGet("templates", Name = "listMigrationTemplates")]
    [ModuleAccess(DataMigrationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MigrationTemplateDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(new ListMigrationTemplatesQuery(query.ReadText("source_system"), query.ReadText("entity_type")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_migration.messages.templates_listed", "Templates loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Saves a mapping template.</summary>
    /// <param name="input">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved template.</returns>
    [HttpPost("templates", Name = "createMigrationTemplate")]
    [ModuleAccess(DataMigrationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MigrationTemplateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create([FromBody] MigrationTemplateInput? input, CancellationToken cancellationToken)
    {
        var command = new SaveMigrationTemplateCommand(input?.Name, input?.SourceSystem, input?.EntityType, input?.ColumnMappings, input?.ValueTransformations);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("data_migration.messages.template_saved", "Template saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Downloads the empty template of an entity.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("templates/download", Name = "downloadMigrationTemplate")]
    [ModuleAccess(DataMigrationRoutes.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Download(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new GetMigrationTemplateFileQuery(query.ReadText("entity_type"), query.ReadText("format"), query.ReadText("locale"));
        var file = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
