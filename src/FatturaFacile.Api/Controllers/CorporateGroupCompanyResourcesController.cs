// <copyright file="CorporateGroupCompanyResourcesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CorporateGroup;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Sites and members of the companies of a corporate group.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CorporateGroupRoutes.Root + "/companies/{id:guid}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CorporateGroupCompanyResourcesController(ISender mediator) : ControllerBase
{
    /// <summary>Lists the sites of a company.</summary>
    /// <param name="id">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("sites", Name = "corporate-group.sites.index")]
    [ModuleAccess(CorporateGroupRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CompanySiteDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Sites(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCompanySitesQuery(id, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return Ok(GridRequestReader.ToResponse(result));
    }

    /// <summary>Creates a site. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The company.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The site.</returns>
    [HttpPost("sites", Name = "corporate-group.sites.store")]
    [ModuleAccess(CorporateGroupRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CompanySiteDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> StoreSite(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateCompanySiteCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CorporateGroupPayload.SiteAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var site = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(site));
    }

    /// <summary>Deletes a site.</summary>
    /// <param name="id">The company.</param>
    /// <param name="siteId">The site.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("sites/{siteId:guid}", Name = "corporate-group.sites.destroy")]
    [ModuleAccess(CorporateGroupRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> DestroySite(Guid id, Guid siteId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCompanySiteCommand(id, siteId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the members of a company (owner and administrators).</summary>
    /// <param name="id">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("members", Name = "corporate-group.members.index")]
    [ModuleAccess(CorporateGroupRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CompanyMemberDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Members(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCompanyMembersQuery(id, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return Ok(GridRequestReader.ToResponse(result));
    }

    /// <summary>Gives a user access to the company, or changes it (owner and administrators).</summary>
    /// <param name="id">The company.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The membership.</returns>
    [HttpPost("members", Name = "corporate-group.members.store")]
    [ModuleAccess(CorporateGroupRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CompanyMemberDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> StoreMember(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveCompanyMemberCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CorporateGroupPayload.MemberAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var member = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(member));
    }

    /// <summary>Removes the access of a user to the company (owner and administrators).</summary>
    /// <param name="id">The company.</param>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("members/{userId:guid}", Name = "corporate-group.members.destroy")]
    [ModuleAccess(CorporateGroupRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> DestroyMember(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RemoveCompanyMemberCommand(id, userId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
