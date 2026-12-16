// <copyright file="AssetCatalogController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AssetManagement;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AssetManagement.Categories;
using FatturaFacile.Application.AssetManagement.Classes;
using FatturaFacile.Application.AssetManagement.FiscalRates;
using FatturaFacile.Application.AssetManagement.Locations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The master data of the asset management module: categories (depreciation presets, fiscal parameters and ledger accounts),
/// operational classes, locations and the official fiscal depreciation rates, module "assets" (Laravel "AssetCatalogController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/eam")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssetCatalogController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints: every member reads, the roles with write access change.</summary>
    public const string Module = "assets";

    /// <summary>Lists the asset categories by code (at most 500).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The categories.</returns>
    [HttpGet("categories", Name = "eam.categories.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AssetCategoryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Categories(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCategoriesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.categories", "Asset categories", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates an asset category. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The category found or saved.</returns>
    [HttpPost("categories", Name = "eam.categories.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetCategoryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreCategory([FromBody] JsonElement body, [FromServices] IValidator<CreateCategoryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.CategoryAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.category_saved", "Asset category saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Reads an asset category.</summary>
    /// <param name="id">The category.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The category found or saved.</returns>
    [HttpGet("categories/{id:guid}", Name = "eam.categories.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<AssetCategoryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowCategory(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCategoryQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.category", "Asset category", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Changes an asset category: only the fields sent change. Assets and books already capitalized keep their parameters; new
    /// assets and newly opened books take the new ones.
    /// </summary>
    /// <param name="id">The category.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The category found or saved.</returns>
    [HttpPut("categories/{id:guid}", Name = "eam.categories.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetCategoryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateCategory(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateCategoryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.CategoryChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.category_saved", "Asset category saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the operational asset classes by code (at most 500).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The classes.</returns>
    [HttpGet("classes", Name = "eam.classes.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AssetClassDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Classes(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListClassesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.classes", "Asset classes", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates an operational asset class. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The class found or saved.</returns>
    [HttpPost("classes", Name = "eam.classes.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetClassDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreClass([FromBody] JsonElement body, [FromServices] IValidator<CreateClassCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.ClassAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.class_saved", "Asset class saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Lists the asset locations by code (at most 1000).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The locations.</returns>
    [HttpGet("locations", Name = "eam.locations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AssetLocationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Locations(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListLocationsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.locations", "Asset locations", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates an asset location. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The location found or saved.</returns>
    [HttpPost("locations", Name = "eam.locations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetLocationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreLocation([FromBody] JsonElement body, [FromServices] IValidator<CreateLocationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.LocationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.location_saved", "Asset location saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Changes an asset location: only the fields sent change.</summary>
    /// <param name="id">The location.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The location found or saved.</returns>
    [HttpPut("locations/{id:guid}", Name = "eam.locations.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AssetLocationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateLocation(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateLocationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AssetManagementPayload.LocationChangeAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.location_saved", "Asset location saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Lists the official fiscal depreciation rates (Swiss AFC/ESTV Merkblatt A 1995 and Italian D.M. 31/12/1988), at most 500.
    /// Query filters: jurisdiction (CH or IT), sector_code, search (category code, category name or sector name) and locale.
    /// </summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="sectorCode">The sector code.</param>
    /// <param name="search">The text to find.</param>
    /// <param name="locale">The locale of the localized category name; the one of the request when left out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rates.</returns>
    [HttpGet("fiscal-rates", Name = "eam.fiscal_rates.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FiscalRateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> FiscalRates(
        [FromQuery(Name = "jurisdiction")] string? jurisdiction,
        [FromQuery(Name = "sector_code")] string? sectorCode,
        [FromQuery(Name = "search")] string? search,
        [FromQuery(Name = "locale")] string? locale,
        CancellationToken cancellationToken)
    {
        var language = string.IsNullOrEmpty(locale) ? RequestLocale.Current().Value : locale;
        var result = await mediator.Send(new ListFiscalRatesQuery(jurisdiction, sectorCode, search, language), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("assetApi.message.fiscal_rates", "Fiscal depreciation rates", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
