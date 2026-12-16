// <copyright file="AssetReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AssetManagement.Alerts;
using FatturaFacile.Application.AssetManagement.Register;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The asset register and the expiry alerts of the assets, module "assets" (Laravel "AssetReportController").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/eam")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssetReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = AssetCatalogController.Module;

    /// <summary>
    /// The asset register (libro cespiti) of a year and ledger: query "year" (required), "ledger_type", "format" (json, csv, pdf),
    /// "jurisdiction" (CH, IT), "locale", "per_page" (50, at most 200) and "page".
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of rows with the heading, the category and grand totals, or the file.</returns>
    [HttpGet("reports/asset-register", Name = "eam.reports.asset_register")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AssetRegisterRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Register(CancellationToken cancellationToken)
    {
        var query = new GetAssetRegisterQuery
        {
            Year = Read("year"),
            LedgerType = Read("ledger_type"),
            Format = Read("format"),
            Jurisdiction = Read("jurisdiction"),
            Locale = Read("locale"),
            PerPage = Read("per_page"),
            Page = Read("page"),
        };
        var report = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (report.File is { } file)
        {
            return File(file.Content.ToArray(), file.ContentType, file.FileName);
        }

        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["current_page"] = report.CurrentPage,
            ["last_page"] = report.LastPage,
            ["total"] = report.Total,
            ["year"] = report.Header.Year,
            ["ledger_type"] = report.Header.LedgerType,
            ["compliance_header"] = report.Header,
            ["category_subtotals"] = report.CategorySubtotals,
            ["totals"] = report.Totals,
        };
        var message = await messages.TranslateAsync("assetApi.message.asset_register", "Asset register", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report.Rows, message, meta));
    }

    /// <summary>Lists the assets whose warranty or insurance expires: query "days" (30, at most 365) and "expired".</summary>
    /// <param name="days">The horizon.</param>
    /// <param name="expired">Whether to include the expired ones.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The assets.</returns>
    [HttpGet("alerts/expiring", Name = "eam.alerts.expiring")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExpiringCoverageDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Expiring([FromQuery] string? days, [FromQuery] string? expired, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListExpiringCoveragesQuery(days, expired), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.expiring_coverages", "Expiring coverages", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? Read(string name) => Request.Query.TryGetValue(name, out var value) ? value.ToString() : null;
}
