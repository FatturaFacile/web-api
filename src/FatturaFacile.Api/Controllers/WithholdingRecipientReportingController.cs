// <copyright file="WithholdingRecipientReportingController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.WithholdingRecipients;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.WithholdingRecipients;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The dashboard, the annual CU and AVS records and the F24 and UniEmens flows (module "withholding_recipients"). Generating and
/// exporting need write access, because they feed the tax filings.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated confirmation messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/withholding-recipients")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class WithholdingRecipientReportingController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "withholding_recipients";

    /// <summary>Gets the recipients with their earnings of the year and compliance alerts.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows, with the totals in the metadata.</returns>
    [HttpGet("dashboard", Name = "withholding-recipients.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RecipientDashboardRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new GetRecipientDashboardQuery(
            reader.ReadText("regime"),
            reader.ReadText("jurisdiction"),
            reader.ReadText("cu_causal"),
            reader.ReadText("search"),
            reader.ReadInt("year"),
            reader.ReadText("only_alerts"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["year"] = result.Year,
            ["recipients"] = result.Rows.Count,
            ["with_alerts"] = result.WithAlerts,
            ["ytd_gross_eur"] = result.YtdGrossEur,
            ["ytd_gross_chf"] = result.YtdGrossChf,
            ["pending_inl"] = result.PendingInl,
        };
        return Ok(ApiResponse.Success(result.Rows, message, meta));
    }

    /// <summary>Lists the annual records of a tax year.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    [HttpGet("annual-returns", Name = "withholding-recipients.annual-returns.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CuRecordDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AnnualReturns(CancellationToken cancellationToken)
    {
        var year = new QueryReader(Request.Query).ReadInt("tax_year");
        var result = await mediator.Send(new ListCuRecordsQuery(year), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["tax_year"] = result.TaxYear };
        return Ok(ApiResponse.Success(result.Records, message, meta));
    }

    /// <summary>Generates the annual records of a tax year. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The tax year and the optional recipient.</param>
    /// <param name="validator">The validator of the command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The generated records.</returns>
    [HttpPost("annual-returns/generate", Name = "withholding-recipients.annual-returns.generate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CuRecordDto>>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> GenerateAnnualReturns([FromBody] JsonElement body, [FromServices] IValidator<GenerateCuRecordsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await WithholdingRecipientPayload.AnnualAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("returnsGenerated", "Annual certifications generated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Exports the annual records of a tax year as CSV.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("annual-returns/export", Name = "withholding-recipients.annual-returns.export")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExportAnnualReturns(CancellationToken cancellationToken)
    {
        var year = new QueryReader(Request.Query).ReadInt("tax_year");
        var file = await mediator.Send(new ExportCuRecordsQuery(year), cancellationToken).ConfigureAwait(false);
        return Download(file);
    }

    /// <summary>Previews the F24 of the compensations paid in a month.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The F24 totals.</returns>
    [HttpGet("flows/f24", Name = "withholding-recipients.flows.f24")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<RecipientF24PreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> F24(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRecipientF24FlowQuery(Month()), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Exports the F24 lines of a month as CSV.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("flows/f24/export", Name = "withholding-recipients.flows.f24.export")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExportF24(CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportRecipientF24FlowQuery(Month()), cancellationToken).ConfigureAwait(false);
        return Download(file);
    }

    /// <summary>Exports the UniEmens Gestione Separata flow of a month as XML.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("flows/uniemens", Name = "withholding-recipients.flows.uniemens")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UniEmens(CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportUniEmensFlowQuery(Month()), cancellationToken).ConfigureAwait(false);
        return Download(file);
    }

    private string? Month() => new QueryReader(Request.Query).ReadText("accrual_month");

    private FileContentResult Download(WithholdingExportFile file) => File(file.Content.ToArray(), file.ContentType, file.FileName);

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("withholdingRecipients.message." + key, fallback, cancellationToken);
}
