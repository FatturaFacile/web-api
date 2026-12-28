// <copyright file="BeekeepingTaxController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Beekeeping;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Beekeeping;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The agricultural VAT of apiculture producers.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/beekeeping")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class BeekeepingTaxController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = BeekeepingApiariesController.Module;
    private const string TaxModule = "beekeeping_tax";

    /// <summary>Returns the agricultural tax profile of a country.</summary>
    /// <param name="country">The country, Italy by default.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("tax/profile", Name = "beekeeping.tax.profile")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TaxProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Profile([FromQuery] string? country, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetTaxProfileQuery(country), cancellationToken).ConfigureAwait(false)));

    /// <summary>Saves the agricultural tax profile.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("tax/profile", Name = "beekeeping.tax.profile.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ModuleAccess(TaxModule, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TaxProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveProfile(
        [FromBody] JsonElement body,
        [FromServices] IValidator<SaveTaxProfileCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await BeekeepingRegisterPayload.TaxProfileAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("beekeeping.message.saved", "Data saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Computes the VAT of a sale; nothing is saved, so read access is enough.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The quote.</returns>
    [HttpPost("tax/quote", Name = "beekeeping.tax.quote")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<TaxQuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Quote(
        [FromBody] JsonElement body,
        [FromServices] IValidator<QuoteTaxQuery> validator,
        CancellationToken cancellationToken)
    {
        var query = await BeekeepingRegisterPayload.QuoteAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }
}
