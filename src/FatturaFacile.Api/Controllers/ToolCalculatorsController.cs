// <copyright file="ToolCalculatorsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.Tools;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Tools.PriceMargin;
using FatturaFacile.Application.Tools.Telework;
using FatturaFacile.Application.Tools.VatCalculator;
using FatturaFacile.Application.Tools.WorkingHours;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The calculators of the "Tools" section. They are stateless: the input is never stored.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(ToolsRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ToolCalculatorsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string PdfType = "application/pdf";

    /// <summary>Lists the VAT rates of the calculators.</summary>
    /// <param name="onDate">The day the rates must be in force; today when omitted.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rates by country.</returns>
    [HttpGet("vat-calculator/rates", Name = "tools.vat-calculator.rates")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<ApiResponse<VatRatesDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> VatRates([FromQuery(Name = "on_date")] DateOnly? onDate, CancellationToken cancellationToken) =>
        await CalculatedAsync(await mediator.Send(new GetVatRatesQuery(onDate), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Calculates VAT.</summary>
    /// <param name="input">The amounts.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    [HttpPost("vat-calculator/calculate", Name = "tools.vat-calculator.calculate")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<ApiResponse<VatCalculationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Vat([FromBody] VatCalculatorInput input, CancellationToken cancellationToken) =>
        await CalculatedAsync(await mediator.Send(new CalculateVatQuery(input), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Calculates margin and markup.</summary>
    /// <param name="input">The cost and the known value.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The figures.</returns>
    [HttpPost("margin-calculator/calculate", Name = "tools.margin-calculator.calculate")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<ApiResponse<MarginResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Margin([FromBody] MarginInput input, CancellationToken cancellationToken) =>
        await CalculatedAsync(await mediator.Send(new CalculateMarginQuery(input), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Calculates a timesheet.</summary>
    /// <param name="input">The timesheet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The days, the totals and the pay.</returns>
    [HttpPost("working-hours/calculate", Name = "tools.working-hours.calculate")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<ApiResponse<WorkingHoursDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> WorkingHours([FromBody] WorkingHoursInput input, CancellationToken cancellationToken) =>
        await CalculatedAsync(await mediator.Send(new CalculateWorkingHoursQuery(input), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Prints a timesheet.</summary>
    /// <param name="input">The timesheet.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpPost("working-hours/pdf", Name = "tools.working-hours.pdf")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, PdfType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> WorkingHoursPdf([FromBody] WorkingHoursInput input, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportWorkingHoursQuery(input), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Calculates the telework share of a year.</summary>
    /// <param name="input">The calendar.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The share, the limits and the calendar.</returns>
    [HttpPost("telework/calculate", Name = "tools.telework.calculate")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<ApiResponse<TeleworkDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Telework([FromBody] TeleworkInput input, CancellationToken cancellationToken) =>
        await CalculatedAsync(await mediator.Send(new CalculateTeleworkQuery(input), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Prints the telework summary of a year.</summary>
    /// <param name="input">The calendar.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpPost("telework/pdf", Name = "tools.telework.pdf")]
    [ModuleAccess(ToolsRoutes.Module)]
    [ProducesResponseType<FileContentResult>(StatusCodes.Status200OK, PdfType)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> TeleworkPdf([FromBody] TeleworkInput input, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportTeleworkQuery(input), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private async Task<IActionResult> CalculatedAsync<T>(T result, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync("tools.messages.calculated", "Calculated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
