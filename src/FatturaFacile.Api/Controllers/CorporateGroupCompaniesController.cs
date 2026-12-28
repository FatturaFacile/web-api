// <copyright file="CorporateGroupCompaniesController.cs" company="Fattura Facile">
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
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Companies of a corporate group and their intercompany accounts.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CorporateGroupRoutes.Root + "/companies")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CorporateGroupCompaniesController(ISender mediator) : ControllerBase
{
    /// <summary>Lists the companies the user reaches.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet(Name = "corporate-group.companies.index")]
    [ModuleAccess(CorporateGroupRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CompanyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListGroupCompaniesQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return Ok(GridRequestReader.ToResponse(result));
    }

    /// <summary>Creates a company (owner and administrators). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created company.</returns>
    [HttpPost(Name = "corporate-group.companies.store")]
    [ModuleAccess(CorporateGroupRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CompanyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateCompanyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CorporateGroupPayload.CompanyAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var company = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(company));
    }

    /// <summary>A company with its sites and intercompany accounts.</summary>
    /// <param name="id">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The company, as answered.</returns>
    [HttpGet("{id:guid}", Name = "corporate-group.companies.show")]
    [ModuleAccess(CorporateGroupRoutes.Module)]
    [ProducesResponseType<ApiResponse<CompanyDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var company = await mediator.Send(new GetGroupCompanyQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(company));
    }

    /// <summary>Changes a company; a field that is not sent keeps its value.</summary>
    /// <param name="id">The company.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The company, as answered.</returns>
    [HttpPut("{id:guid}", Name = "corporate-group.companies.update")]
    [ModuleAccess(CorporateGroupRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CompanyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateGroupCompanyCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CorporateGroupPayload.CompanyChangesAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var company = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(company));
    }

    /// <summary>Deletes a company (owner and administrators).</summary>
    /// <param name="id">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "corporate-group.companies.destroy")]
    [ModuleAccess(CorporateGroupRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteGroupCompanyCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>The intercompany accounts of a company; the data is null when none is set.</summary>
    /// <param name="id">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts.</returns>
    [HttpGet("{id:guid}/accounting-settings", Name = "corporate-group.settings.show")]
    [ModuleAccess(CorporateGroupRoutes.Module)]
    [ProducesResponseType<ApiResponse<CompanyAccountingSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Settings(Guid id, CancellationToken cancellationToken)
    {
        var settings = await mediator.Send(new GetAccountingSettingsQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings));
    }

    /// <summary>Sets the intercompany accounts of a company.</summary>
    /// <param name="id">The company.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounts.</returns>
    [HttpPut("{id:guid}/accounting-settings", Name = "corporate-group.settings.update")]
    [ModuleAccess(CorporateGroupRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CompanyAccountingSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> UpdateSettings(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateAccountingSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CorporateGroupPayload.AccountingSettingsAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var settings = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings));
    }
}
