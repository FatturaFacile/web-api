// <copyright file="IntrastatProductProfilesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Intrastat;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Intrastat;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The INTRASTAT profiles of the products (Laravel "ProductProfileController", module "intrastat").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/intrastat/product-profiles")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntrastatProductProfilesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = IntrastatCodesController.Module;

    /// <summary>Lists the profiles of the products, with the name of each product.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "intrastat.product-profiles.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IntrastatProductProfileDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListIntrastatProductProfilesQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "intrastat.message.product_profiles_listed", "INTRA product profiles retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates or changes the profile of a product; a field that is not sent keeps its value, and the supply kind is required.</summary>
    /// <param name="productId">The product.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{productId:guid}", Name = "intrastat.product-profiles.upsert")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntrastatProductProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Upsert(Guid productId, [FromBody] JsonElement body, [FromServices] IValidator<SaveIntrastatProductProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntrastatPayload.ProductProfileAsync(productId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("intrastat.message.product_profile_saved", "INTRA product profile saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes the profile of a product.</summary>
    /// <param name="productId">The product.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty response.</returns>
    [HttpDelete("{productId:guid}", Name = "intrastat.product-profiles.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid productId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteIntrastatProductProfileCommand(productId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
