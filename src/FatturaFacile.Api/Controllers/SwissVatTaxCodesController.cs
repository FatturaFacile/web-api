// <copyright file="SwissVatTaxCodesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.SwissVat;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SwissVat.Setup;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The Swiss VAT tax codes and the flat rate sectors (Laravel "SwissVatTaxCodeController", module "swiss_vat"): the reads need the
/// read level of the module, the changes the write level. Shared tax codes (without a tenant) are listed but cannot be changed.
/// Send an "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SwissVatModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SwissVatTaxCodesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the flat rate (Saldosteuersatz) sectors.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sectors.</returns>
    [HttpGet("sss-sectors", Name = "swiss-vat.sss-sectors.index")]
    [ModuleAccess(SwissVatModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SssSectorDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> SssSectors(CancellationToken cancellationToken)
    {
        var sectors = await mediator.Send(new ListSssSectorsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(sectors));
    }

    /// <summary>
    /// Lists the tax codes of the tenant together with the shared ones.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tax codes.</returns>
    [HttpGet("tax-codes", Name = "swiss-vat.tax-codes.index")]
    [ModuleAccess(SwissVatModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SwissVatTaxCodeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var codes = await mediator.Send(new ListSwissVatTaxCodesQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(codes));
    }

    /// <summary>
    /// Creates a tax code.
    /// </summary>
    /// <param name="body">The "code", "name", "rate_type", "rate_percent", "afc_box" and "effective_from" and the optional fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tax code.</returns>
    [HttpPost("tax-codes", Name = "swiss-vat.tax-codes.store")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissVatTaxCodeDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveSwissVatTaxCodeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SwissVatTaxCodePayload.Parse(body).ToCommandAsync(id: null, validator, cancellationToken).ConfigureAwait(false);
        var code = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.tax_code_created", "Tax code created successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(code, message));
    }

    /// <summary>
    /// Updates the supplied fields of a tax code; its code never changes.
    /// </summary>
    /// <param name="id">The tax code identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tax code.</returns>
    [HttpPut("tax-codes/{id:guid}", Name = "swiss-vat.tax-codes.update")]
    [ModuleAccess(SwissVatModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SwissVatTaxCodeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveSwissVatTaxCodeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SwissVatTaxCodePayload.Parse(body).ToCommandAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var code = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("swiss_vat.messages.tax_code_updated", "Tax code updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(code, message));
    }
}
