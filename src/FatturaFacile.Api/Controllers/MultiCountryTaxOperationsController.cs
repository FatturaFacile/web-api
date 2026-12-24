// <copyright file="MultiCountryTaxOperationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TaxEngine;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.MultiCountryTaxEngine;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The resolution, checks and reporting of the multi-country tax engine (module "tax_engine").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tax-engine")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MultiCountryTaxOperationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = TaxEngineDeterminationController.Module;

    /// <summary>Resolves the tax regime of a supply; read access is enough.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("resolve", Name = "tax-engine.resolve")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TaxResolutionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resolve([FromBody] JsonElement body, [FromServices] IValidator<ResolveTaxCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MultiCountryTaxPayload.SupplyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("multi_country_tax.message.resolved", "Tax regime resolved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Checks the format of a VAT or UID number.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("validate-vat", Name = "tax-engine.validate-vat")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<VatValidationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ValidateVat([FromBody] JsonElement body, [FromServices] IValidator<ValidateVatCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MultiCountryTaxPayload.ValidateVatAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("multi_country_tax.message.vat_validated", "VAT/UID validation completed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Builds the UBL 2.1 document of a supply.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("peppol-xml", Name = "tax-engine.peppol-xml")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PeppolXmlDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PeppolXml([FromBody] JsonElement body, [FromServices] IValidator<GeneratePeppolXmlCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MultiCountryTaxPayload.SupplyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("multi_country_tax.message.xml_generated", "Peppol BIS 3.0 XML generated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the OSS totals and reporting records of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("periodic-summary", Name = "tax-engine.periodic-summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PeriodicSummaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> PeriodicSummary(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPeriodicTaxSummaryQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("multi_country_tax.message.summary_loaded", "Periodic tax and ViDA DRR summary retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records a ViDA digital reporting record. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("vida-drr", Name = "tax-engine.vida-drr")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ViDaDrrSubmissionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmitViDaDrr([FromBody] JsonElement body, [FromServices] IValidator<SubmitViDaDrrCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MultiCountryTaxPayload.SupplyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("multi_country_tax.message.drr_recorded", "ViDA DRR submission recorded.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
