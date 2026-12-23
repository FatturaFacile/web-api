// <copyright file="TaxEngineDeterminationController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.TaxEngine;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TaxEngine;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The tax determination of the international tax engine (module "tax_engine").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tax-engine")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TaxEngineDeterminationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module of the international tax engine.</summary>
    public const string Module = "tax_engine";

    /// <summary>Determines the VAT treatment of a document line; nothing is saved, so read access is enough.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The treatment.</returns>
    [HttpPost("determine", Name = "tax-engine.determine")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TaxDeterminationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Determine([FromBody] JsonElement body, [FromServices] IValidator<DetermineTaxTreatmentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxEnginePayload.DetermineAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.determined", "The tax treatment was determined.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets every text and catalogue of the module in the language of the request.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dictionary.</returns>
    [HttpGet("dictionary", Name = "tax-engine.dictionary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TaxEngineDictionaryDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Dictionary(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTaxEngineDictionaryQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("tax_engine.message.loaded", "Data retrieved successfully.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
