// <copyright file="AssociationNonProfitController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.NonProfit;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The overview of the non-profit area.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/nonprofit")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationNonProfitController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Members, dues, funds and donations of a year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dashboard", Name = "associations.nonprofit.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<NonProfitDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dashboard([FromQuery] int? year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNonProfitDashboardQuery(year), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.dashboard_loaded", "Dashboard retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates the default categories, fee plans, family discount and fund templates.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("defaults", Name = "associations.nonprofit.defaults")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NonProfitDefaultsDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Defaults([FromBody] ApplyAssociationNonProfitDefaultsPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return DefaultsCoreAsync(payload, cancellationToken);
    }

    /// <summary>A Swiss QR-bill without an amount for a voluntary donation.</summary>
    /// <param name="message">The message of the slip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("donation-slip", Name = "associations.nonprofit.donation-slip")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DonationSlip([FromQuery] string? message, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDonationSlipQuery(message), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    private async Task<IActionResult> DefaultsCoreAsync(ApplyAssociationNonProfitDefaultsPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApplyNonProfitDefaultsCommand(payload.Amounts, payload.FamilyDiscountPercentage, payload.FundTemplates ?? false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.defaults_applied", "Defaults created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
