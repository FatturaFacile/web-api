// <copyright file="CrmCustomersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Customers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The overview and history of a customer.</summary>
/// <param name="mediator">The request sender.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm/customers")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmCustomersController(ISender mediator) : ControllerBase
{
    private const string Module = "crm";

    /// <summary>Reads everything about a customer.</summary>
    /// <param name="id">The account.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The overview.</returns>
    [HttpGet("{id:guid}/360")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Summary(Guid id, CancellationToken cancellationToken) =>
        Ok(new { data = await mediator.Send(new GetCrmCustomerSummaryQuery(id), cancellationToken).ConfigureAwait(false) });

    /// <summary>Lists what happened with a customer.</summary>
    /// <param name="id">The account.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="limit">The most events.</param>
    /// <param name="listed">The kinds as the screen sends them, "types[]=a&amp;types[]=b".</param>
    /// <param name="types">The kinds as "types=a&amp;types=b".</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The events, newest first.</returns>
    [HttpGet("{id:guid}/timeline")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Timeline(
        Guid id,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int? limit,
        [FromQuery(Name = "types[]")] string[]? listed,
        [FromQuery] string[]? types,
        CancellationToken cancellationToken)
    {
        var kinds = (listed ?? []).Concat(types ?? []).Where(t => !string.IsNullOrEmpty(t)).ToList();
        var query = new GetCrmCustomerTimelineQuery { AccountId = id, Types = kinds, From = from, To = to, Limit = limit };
        return Ok(new { data = await mediator.Send(query, cancellationToken).ConfigureAwait(false) });
    }
}
