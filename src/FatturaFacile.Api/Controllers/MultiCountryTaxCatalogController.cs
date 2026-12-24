// <copyright file="MultiCountryTaxCatalogController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TaxEngine;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.MultiCountryTaxEngine;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The jurisdictions, rates and rule matrix of the multi-country tax engine (module "tax_engine").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tax-engine")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class MultiCountryTaxCatalogController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = TaxEngineDeterminationController.Module;

    /// <summary>Lists the active jurisdictions with their rates.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list.</returns>
    [HttpGet("jurisdictions", Name = "tax-engine.jurisdictions.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TaxJurisdictionDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Jurisdictions(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTaxJurisdictionsQuery(GridRequestReader.Read(Request.Query, GridRequest.MaxPerPage)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "multi_country_tax.message.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Stores a rate of the company. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("rate-versions", Name = "tax-engine.rate-versions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxRateVersionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreRateVersion([FromBody] JsonElement body, [FromServices] IValidator<CreateTaxRateVersionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MultiCountryTaxPayload.RateVersionAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("multi_country_tax.message.rate_created", "Tax rate version created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the active rules by priority.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The list.</returns>
    [HttpGet("rules-matrix", Name = "tax-engine.rules-matrix.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TaxMatrixRuleDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Rules(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTaxMatrixRulesQuery(GridRequestReader.Read(Request.Query, GridRequest.MaxPerPage)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "multi_country_tax.message.listed", "List retrieved successfully.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Stores a rule of the company. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("rules-matrix", Name = "tax-engine.rules-matrix.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxMatrixRuleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreRule([FromBody] JsonElement body, [FromServices] IValidator<CreateTaxMatrixRuleCommand> validator, CancellationToken cancellationToken)
    {
        var command = await MultiCountryTaxPayload.RuleAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("multi_country_tax.message.rule_created", "Tax rule created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
