// <copyright file="CompaniesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Companies of the active tenant.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/companies")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CompaniesController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// The module guarding the companies.
    /// </summary>
    public const string Module = "platform_scale";

    /// <summary>
    /// Lists the companies with the grid protocol (filters, sort, pagination, distinct values).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CompanyDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCompaniesQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return Ok(GridRequestReader.ToResponse(result));
    }

    /// <summary>
    /// Gets a company.
    /// </summary>
    /// <param name="id">The company identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The company.</returns>
    [HttpGet("{id:guid}", Name = "companies.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CompanyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Get(Guid id, CancellationToken cancellationToken)
    {
        var company = await mediator.Send(new GetCompanyQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(company));
    }

    /// <summary>
    /// Creates a company. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="command">The company data.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created company.</returns>
    [HttpPost]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CompanyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Create([FromBody] CreateCompanyCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return CreateCoreAsync(command, cancellationToken);
    }

    private async Task<IActionResult> CreateCoreAsync(CreateCompanyCommand command, CancellationToken cancellationToken)
    {
        // The HTTP idempotency middleware owns the key: the in-process behavior must not record it a second time.
        var company = await mediator.Send(command with { IdempotencyKey = null }, cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("companies.show", new { id = company.Id, version = "1" }, ApiResponse.Created(company));
    }
}
