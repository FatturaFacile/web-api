// <copyright file="TaxPaymentsReferenceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.TaxPayments;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.TaxPayments;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The codici tributo, the legal interest rates and the fiscal profile (Laravel "ReferenceController", module "tax_payments").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tax-payments")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TaxPaymentsReferenceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "tax_payments";

    /// <summary>Lists the codici tributo with their compilation rules; "search" matches a part of the code.</summary>
    /// <param name="search">A part of the code.</param>
    /// <param name="section">Only this section.</param>
    /// <param name="group">Only this tax group.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("tax-codes", Name = "tax-payments.tax-codes")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TaxPaymentCodeDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TaxCodes([FromQuery] string? search, [FromQuery] string? section, [FromQuery] string? group, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTaxPaymentCodesQuery(search, section, group), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the statutory legal interest rates, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("legal-interest-rates", Name = "tax-payments.legal-rates")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LegalInterestRateDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> LegalRates(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListLegalInterestRatesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Gets the fiscal profile of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("profile", Name = "tax-payments.profile.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TaxpayerProfileDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTaxpayerProfileQuery(), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes the fiscal profile; a field that is not sent keeps its value.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("profile", Name = "tax-payments.profile.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxpayerProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateProfile([FromBody] JsonElement body, [FromServices] IValidator<SaveTaxpayerProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await TaxPaymentPayload.ProfileAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("profile_saved", "Taxpayer profile saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }


    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("TAXPAY.MSG." + key, fallback, cancellationToken);
}
