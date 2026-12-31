// <copyright file="AnalyticsSemanticController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Analytics;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Analytics.Designer;
using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The semantic layer and the report designer (module "analytics"). The module of each dataset is checked too.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(AnalyticsRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AnalyticsSemanticController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string TruncatedHeader = "X-Report-Truncated";

    /// <summary>The datasets the caller may read and the options of the designer.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("semantic/catalog", Name = "analytics.semantic.catalog")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<SemanticCatalogDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Catalog(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSemanticCatalogQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("catalogLoaded", "Catalog retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The datasets the caller may read.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("semantic/datasets", Name = "analytics.semantic.datasets")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SemanticDatasetDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Datasets(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListSemanticDatasetsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("datasetsListed", "Datasets retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>One dataset.</summary>
    /// <param name="dataset">The key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("semantic/datasets/{dataset}", Name = "analytics.semantic.dataset")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<SemanticDatasetDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowDataset(string dataset, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSemanticDatasetQuery(dataset), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("datasetLoaded", "Dataset retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Calculates a report that is not saved.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("designer/run", Name = "analytics.designer.run")]
    [ModuleAccess(AnalyticsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ReportResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Run([FromBody] JsonElement body, [FromServices] IValidator<RunReportQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new RunReportQuery(ReportPayload.Document(reader, body), reader.ReadInt(body, "page").Value, reader.ReadInt(body, "per_page").Value);
        var checkedQuery = await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(checkedQuery, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("reportCalculated", "Report calculated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>The pivot matrix of a report that is not saved.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("designer/pivot", Name = "analytics.designer.pivot")]
    [ModuleAccess(AnalyticsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PivotResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Pivot([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PivotReportQuery(ReportPayload.Document(reader, body));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("reportCalculated", "Report calculated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Exports a report that is not saved (CSV, Excel CSV, xlsx, PDF or JSON).</summary>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpPost("designer/export", Name = "analytics.designer.export")]
    [ModuleAccess(AnalyticsRoutes.Module, ModuleAccessLevel.Write)]
    [Produces("text/csv", "application/pdf", "application/json", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Export([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExportReportCommand(
            ReportPayload.Document(reader, body),
            reader.ReadString(body, "format").Value,
            reader.ReadString(body, "locale").Value);
        var export = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        Response.Headers[TruncatedHeader] = export.Truncated ? "true" : "false";
        return File(export.Content.ToArray(), AnalyticsContentTypes.Of(export.FileName), export.FileName);
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(AnalyticsRoutes.Messages + key, fallback, cancellationToken);
}
