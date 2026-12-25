// <copyright file="AnalyticsDesignedReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Analytics;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Analytics.Designer;
using FatturaFacile.Application.Analytics.Pivot;
using FatturaFacile.Application.Analytics.Semantic;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Saved designed reports (module "analytics"). Run, pivot and export answer GET (parameters in the query) and POST
/// (parameters in the body).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(AnalyticsRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AnalyticsDesignedReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string TruncatedHeader = "X-Report-Truncated";

    /// <summary>The reports the caller sees.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("designed-reports", Name = "analytics.designed-reports.index")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DesignedReportDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var request = new ListDesignedReportsQuery(GridRequestReader.Read(Request.Query, GridRequest.MaxPerPage));
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        return result.IsValues
            ? Ok(ApiResponse.Values(result.Values!))
            : Ok(ApiResponse.Paged(result.Page!, await MessageAsync("reportsListed", "Saved reports retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Saves a report. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("designed-reports", Name = "analytics.designed-reports.store")]
    [ModuleAccess(AnalyticsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DesignedReportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveDesignedReportCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ReportPayload.SaveAsync(body, id: null, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("reportSaved", "Report definition saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A saved report.</summary>
    /// <param name="id">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("designed-reports/{id:guid}", Name = "analytics.designed-reports.show")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<DesignedReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDesignedReportQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("reportLoaded", "Report definition retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Changes a saved report (owner or administrator).</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("designed-reports/{id:guid}", Name = "analytics.designed-reports.update")]
    [ModuleAccess(AnalyticsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DesignedReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveDesignedReportCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ReportPayload.SaveAsync(body, id, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("reportUpdated", "Report definition updated", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Deletes a saved report (owner or administrator).</summary>
    /// <param name="id">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("designed-reports/{id:guid}", Name = "analytics.designed-reports.destroy")]
    [ModuleAccess(AnalyticsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteDesignedReportCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("reportDeleted", "Report definition deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>One page of a saved report as of today.</summary>
    /// <param name="id">The report.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The rows of a page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("designed-reports/{id:guid}/run", Name = "analytics.designed-reports.run")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<ReportResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Run(
        Guid id,
        [FromQuery] string? page,
        [FromQuery(Name = "per_page")] string? perPage,
        CancellationToken cancellationToken) =>
        RunAsync(new RunDesignedReportQuery(id, Number(page), Number(perPage)), cancellationToken);

    /// <summary>One page of a saved report as of today, with the paging in the body.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("designed-reports/{id:guid}/run", Name = "analytics.designed-reports.run.post")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<ReportResultDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> RunPost(
        Guid id,
        [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RunDesignedReportQuery> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var input = body ?? default;
        var query = input.ValueKind == JsonValueKind.Object
            ? new RunDesignedReportQuery(id, reader.ReadInt(input, "page").Value, reader.ReadInt(input, "per_page").Value)
            : new RunDesignedReportQuery(id, Page: null, PerPage: null);
        var checkedQuery = await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false);
        return await RunAsync(checkedQuery, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>The pivot matrix of a saved report.</summary>
    /// <param name="id">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("designed-reports/{id:guid}/pivot", Name = "analytics.designed-reports.pivot")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<PivotResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Pivot(Guid id, CancellationToken cancellationToken) => PivotAsync(id, cancellationToken);

    /// <summary>The pivot matrix of a saved report.</summary>
    /// <param name="id">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("designed-reports/{id:guid}/pivot", Name = "analytics.designed-reports.pivot.post")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [ProducesResponseType<ApiResponse<PivotResultDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> PivotPost(Guid id, CancellationToken cancellationToken) => PivotAsync(id, cancellationToken);

    /// <summary>Exports a saved report (CSV by default, Excel CSV, xlsx, PDF or JSON).</summary>
    /// <param name="id">The report.</param>
    /// <param name="format">The format.</param>
    /// <param name="locale">The regional locale.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("designed-reports/{id:guid}/export", Name = "analytics.designed-reports.export")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [Produces("text/csv", "application/pdf", "application/json", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Export(Guid id, [FromQuery] string? format, [FromQuery] string? locale, CancellationToken cancellationToken) =>
        ExportAsync(id, format, locale, cancellationToken);

    /// <summary>Exports a saved report, with format and locale in the body.</summary>
    /// <param name="id">The report.</param>
    /// <param name="body">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpPost("designed-reports/{id:guid}/export", Name = "analytics.designed-reports.export.post")]
    [ModuleAccess(AnalyticsRoutes.Module)]
    [Produces("text/csv", "application/pdf", "application/json", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet")]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public Task<IActionResult> ExportPost(
        Guid id,
        [FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] JsonElement? body,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var input = body ?? default;
        var isObject = input.ValueKind == JsonValueKind.Object;
        return ExportAsync(
            id,
            isObject ? reader.ReadString(input, "format").Value : null,
            isObject ? reader.ReadString(input, "locale").Value : null,
            cancellationToken);
    }

    private static int? Number(string? text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return null;
        }

        // Anything that is not a number fails the range rule of the validator.
        return int.TryParse(text, System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var value) ? value : 0;
    }

    private async Task<IActionResult> RunAsync(RunDesignedReportQuery query, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("reportCalculated", "Report calculated", cancellationToken).ConfigureAwait(false)));
    }

    private async Task<IActionResult> PivotAsync(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new PivotDesignedReportQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await MessageAsync("reportCalculated", "Report calculated", cancellationToken).ConfigureAwait(false)));
    }

    private async Task<IActionResult> ExportAsync(Guid id, string? format, string? locale, CancellationToken cancellationToken)
    {
        var command = new ExportDesignedReportCommand(id, format ?? "csv", locale);
        var export = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        Response.Headers[TruncatedHeader] = export.Truncated ? "true" : "false";
        return File(export.Content.ToArray(), AnalyticsContentTypes.Of(export.FileName), export.FileName);
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(AnalyticsRoutes.Messages + key, fallback, cancellationToken);
}
