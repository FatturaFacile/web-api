// <copyright file="SupplierMasterRatingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Vendor ratings, order eligibility and overrides (module "procurement").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(SupplierMasterRoute.Base)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierMasterRatingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Recalculates every supplier.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("ratings/recalculate", Name = "supplier-master.ratings.recalculate-all")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    public async Task<IActionResult> RatingsRecalculateAll(CancellationToken cancellationToken)
    {
        var rated = await mediator.Send(new RecalculateAllRatingsCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(new { rated }, message));
    }

    /// <summary>Shows the rating of a supplier.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("suppliers/{id:guid}/rating", Name = "supplier-master.rating.show")]
    [ModuleAccess(SupplierMasterRoute.Module)]
    [ProducesResponseType<ApiResponse<SupplierRatingView>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RatingShow(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSupplierRatingQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.loaded", "Data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists past ratings.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("suppliers/{id:guid}/rating/history", Name = "supplier-master.rating.history")]
    [ModuleAccess(SupplierMasterRoute.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RatingHistoryDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RatingHistory(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRatingHistoryQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.loaded", "Data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Recalculates a rating.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("suppliers/{id:guid}/rating/recalculate", Name = "supplier-master.rating.recalculate")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<VendorRatingResult>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RatingRecalculate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RecalculateRatingCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows whether a supplier passes a stage.</summary>
    /// <param name="id">The id.</param>
    /// <param name="stage">The stage.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("suppliers/{id:guid}/po-eligibility", Name = "supplier-master.eligibility")]
    [ModuleAccess(SupplierMasterRoute.Module)]
    [ProducesResponseType<ApiResponse<PoEligibilityDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Eligibility(Guid id, [FromQuery] string? stage, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPoEligibilityQuery(id, stage), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.loaded", "Data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the overrides.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("suppliers/{id:guid}/overrides", Name = "supplier-master.overrides.index")]
    [ModuleAccess(SupplierMasterRoute.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PoOverrideDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> OverridesIndex(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPoOverridesQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.loaded", "Data retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Grants an override.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("suppliers/{id:guid}/overrides", Name = "supplier-master.overrides.store")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PoOverrideDto>>(StatusCodes.Status201Created)]
    public Task<IActionResult> OverridesStore(Guid id, [FromBody] GrantPoOverrideCommand body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(body);
        return OverridesStoreCoreAsync(id, body, cancellationToken);
    }

    /// <summary>Revokes an override.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("overrides/{id:guid}/revoke", Name = "supplier-master.overrides.revoke")]
    [ModuleAccess(SupplierMasterRoute.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PoOverrideDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> OverridesRevoke(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RevokePoOverrideCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> OverridesStoreCoreAsync(Guid id, GrantPoOverrideCommand body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(body with { SupplierId = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("supplier_master.message.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
