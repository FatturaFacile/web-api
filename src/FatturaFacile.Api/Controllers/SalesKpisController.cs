// <copyright file="SalesKpisController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Kpis;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The sales indicators of a period (Laravel "SalesKpiController", module "invoicing").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/sales/kpis")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SalesKpisController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Computes the order backlog, the fill rate, the quote conversion and the returns of a period ("from" and "to" required).
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The indicators.</returns>
    [HttpGet("", Name = "sales.kpis")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<SalesKpisDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromServices] IValidator<GetSalesKpisQuery> validator, CancellationToken cancellationToken)
    {
        var fields = Request.Query.ToJsonObject();
        var reader = new JsonFieldReader();
        var query = new GetSalesKpisQuery
        {
            From = reader.ReadDateOnly(fields, "from"),
            To = reader.ReadDateOnly(fields, "to"),
        };
        var kpis = await mediator.Send(await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("sales.messages.kpis", "Sales indicators computed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(kpis, message));
    }
}
