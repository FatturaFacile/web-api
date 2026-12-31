// <copyright file="AdrCatalogController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DangerousGoods;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DangerousGoods;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The ADR UN catalogue and mixed loading rules (module "dangerous_goods").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AdrCatalogController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "dangerous_goods";

    /// <summary>Searches the UN catalogue.</summary>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("adr/un-catalog", Name = "adr.un-catalog.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListAdrUnCatalogQuery(query.ReadText("q"), query.ReadText("hazard_class"), query.ReadText("packing_group"), query.ReadText("tunnel_code"), query.ReadInt("page"), query.ReadInt("per_page"));
        var page = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.listed", "Records retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(page, message));
    }

    /// <summary>Reads a catalogue entry.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("adr/un-catalog/{id:guid}", Name = "adr.un-catalog.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAdrUnCatalogEntryQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.loaded", "Record retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Adds a company catalogue entry.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("adr/un-catalog", Name = "adr.un-catalog.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveAdrUnCatalogEntryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DangerousGoodsPayload.CatalogEntryAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.catalog_saved", "UN entry saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    /// <summary>Changes a company catalogue entry.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPut("adr/un-catalog/{id:guid}", Name = "adr.un-catalog.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveAdrUnCatalogEntryCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DangerousGoodsPayload.CatalogEntryAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.catalog_saved", "UN entry saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a company catalogue entry.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpDelete("adr/un-catalog/{id:guid}", Name = "adr.un-catalog.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteAdrUnCatalogEntryCommand { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.catalog_deleted", "Record deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Lists the mixed loading rules.</summary>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("adr/mixed-loading-rules", Name = "adr.mixed-loading-rules.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Rules(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListAdrMixedLoadingRulesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.listed", "Records retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
