// <copyright file="FiscalEngineController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.FiscalEngine;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalEngine.Queries;
using FatturaFacile.Application.FiscalEngine.Xml;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The country engines (rates, stamp duty and withholding by supply date) and the preventive XML schema check.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-engine")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class FiscalEngineController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The permission module.</summary>
    public const string Module = "fiscal_engine";

    private const string LoadedKey = "fiscal_engine.messages.loaded";
    private const string LoadedMessage = "Fiscal engine data loaded.";

    /// <summary>Lists the countries with a fiscal engine.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The country codes.</returns>
    [HttpGet("countries", Name = "fiscal-engine.countries")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<string>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Countries(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new ListFiscalCountriesQuery(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Lists the schemas the preventive check knows.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The schemas.</returns>
    [HttpGet("xml-schemas", Name = "fiscal-engine.xml-schemas")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<XmlSchemaDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> XmlSchemas(CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new ListXmlSchemasQuery(), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Checks an XML document ("xml", optional "schema") without signing or sending it.</summary>
    /// <param name="body">The request.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report.</returns>
    [HttpPost("xml-preflight", Name = "fiscal-engine.xml-preflight")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<XmlPreflightReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preflight([FromBody] JsonElement body, [FromServices] IValidator<PreflightXmlQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FiscalEnginePayload.PreflightAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var report = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_engine.messages.preflight_done", "The document was checked against its schema.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(report, message));
    }

    /// <summary>Gets the VAT rates in force on a supply date.</summary>
    /// <param name="country">The country code.</param>
    /// <param name="on">The supply date, today when absent.</param>
    /// <param name="amount">An amount (validated only).</param>
    /// <param name="code">A rule code (validated only).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rates.</returns>
    [HttpGet("{country:alpha:length(2)}/vat-rates", Name = "fiscal-engine.vat-rates")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FiscalVatRatesDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> VatRates(string country, [FromQuery] string? on, [FromQuery] string? amount, [FromQuery] string? code, CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetFiscalVatRatesQuery(country, on, amount, code), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Gets the stamp duty of a document without VAT.</summary>
    /// <param name="country">The country code.</param>
    /// <param name="on">The supply date, today when absent.</param>
    /// <param name="amount">The amount without VAT.</param>
    /// <param name="code">A rule code (validated only).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The duty.</returns>
    [HttpGet("{country:alpha:length(2)}/stamp-duty", Name = "fiscal-engine.stamp-duty")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FiscalStampDutyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StampDuty(string country, [FromQuery] string? on, [FromQuery] string? amount, [FromQuery] string? code, CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetFiscalStampDutyQuery(country, on, amount, code), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Gets the tax withheld at source on a gross amount.</summary>
    /// <param name="country">The country code.</param>
    /// <param name="on">The supply date, today when absent.</param>
    /// <param name="amount">The gross amount.</param>
    /// <param name="code">The rule code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The withholding.</returns>
    [HttpGet("{country:alpha:length(2)}/withholding", Name = "fiscal-engine.withholding")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FiscalWithholdingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Withholding(string country, [FromQuery] string? on, [FromQuery] string? amount, [FromQuery] string? code, CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetFiscalWithholdingQuery(country, on, amount, code), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    private async Task<IActionResult> LoadedAsync<T>(T data, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(LoadedKey, LoadedMessage, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(data, message));
    }
}
