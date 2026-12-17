// <copyright file="QualityInspectionAnalyticsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Quality.Analytics;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Control charts and cost of poor quality.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The response messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/quality")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class QualityInspectionAnalyticsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "quality";

    /// <summary>X-bar / R chart, specification limits, Cp and Cpk of a quantitative parameter (parameter_id, product_id, from, to, limit).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The chart.</returns>
    [HttpGet("spc-charts", Name = "quality.spc-charts")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<SpcChartDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Spc(CancellationToken cancellationToken)
    {
        var query = new GetSpcChartQuery
        {
            ParameterId = Text("parameter_id"),
            ProductId = Text("product_id"),
            From = Text("from"),
            To = Text("to"),
            Limit = Text("limit"),
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.spc_chart", "Control chart", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Cost of poor quality with the quality indicators (from, to, product_id, supplier_id).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The analytics.</returns>
    [HttpGet("copq-analytics", Name = "quality.copq-analytics")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<CopqAnalyticsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Copq(CancellationToken cancellationToken)
    {
        var query = new GetCopqAnalyticsQuery
        {
            From = Text("from"),
            To = Text("to"),
            ProductId = Text("product_id"),
            SupplierId = Text("supplier_id"),
        };
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("quality.message.copq", "Cost of poor quality", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string? Text(string key) => Request.Query[key].ToString() is { Length: > 0 } value ? value : null;
}
