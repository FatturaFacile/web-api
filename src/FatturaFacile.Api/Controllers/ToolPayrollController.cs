// <copyright file="ToolPayrollController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Tools;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Tools.EmployerCost;
using FatturaFacile.Application.Tools.NetSalary;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The payroll utilities of the "Tools" section: net salary and employer cost. The results are estimates; salary and personal
/// data are never stored. The withholding tax tariffs are imported through the payroll module.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ToolsRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ToolPayrollController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string PdfType = "application/pdf";

    /// <summary>Lists the cantons whose withholding tax tariff of a year was imported.</summary>
    /// <param name="year">The calendar year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cantons.</returns>
    [HttpGet("net-salary/tariffs", Name = "tools.net-salary.tariffs")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<NetSalaryTariffDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Tariffs([FromQuery] int year, CancellationToken cancellationToken) =>
        await CalculatedAsync(await mediator.Send(new ListNetSalaryTariffsQuery(year), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Estimates a net salary.</summary>
    /// <param name="input">The salary and the tax situation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The deductions and the net.</returns>
    [HttpPost("net-salary/calculate", Name = "tools.net-salary.calculate")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<ApiResponse<NetSalaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> NetSalary([FromBody] NetSalaryInput input, CancellationToken cancellationToken) =>
        await CalculatedAsync(await mediator.Send(new CalculateNetSalaryQuery(input), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Prints a net salary estimate.</summary>
    /// <param name="input">The salary and the tax situation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpPost("net-salary/pdf", Name = "tools.net-salary.pdf")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, PdfType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> NetSalaryPdf([FromBody] NetSalaryInput input, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportNetSalaryQuery(input), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Estimates what an employee costs.</summary>
    /// <param name="input">The salary and the company rates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contributions and the total.</returns>
    [HttpPost("employer-cost/calculate", Name = "tools.employer-cost.calculate")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<ApiResponse<EmployerCostDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> EmployerCost([FromBody] EmployerCostInput input, CancellationToken cancellationToken) =>
        await CalculatedAsync(await mediator.Send(new CalculateEmployerCostQuery(input), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Prints an employer cost estimate.</summary>
    /// <param name="input">The salary and the company rates.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpPost("employer-cost/pdf", Name = "tools.employer-cost.pdf")]
    [ModuleAccess(ToolsRoutes.Module)]
    [NeverStoreRequest]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, PdfType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> EmployerCostPdf([FromBody] EmployerCostInput input, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportEmployerCostQuery(input), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private async Task<IActionResult> CalculatedAsync<T>(T result, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("tools.messages.calculated", "Calculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
