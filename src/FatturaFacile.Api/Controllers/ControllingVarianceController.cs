// <copyright file="ControllingVarianceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Controlling;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Controlling.Variance;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The variance analysis (actual, budget, rolling forecast, prior year) and the margin bridge, module "controlling".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/analytics/variance")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ControllingVarianceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "controlling";

    /// <summary>Compares the actuals by "group_by" for "period_mode", "month" and "fiscal_year", with "budget_id" and "forecast_id".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "analytics.variance")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<VarianceReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetVarianceQuery(ControllingBudgetPayload.Variance(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (string.Equals(result.GroupBy, VarianceContract.Nature, StringComparison.Ordinal))
        {
            var rows = new List<VarianceRowDto>(result.Data.Count);
            foreach (var row in result.Data)
            {
                var label = await messages.TranslateAsync($"controllingApi.nature.{row.Key}", row.Label, cancellationToken).ConfigureAwait(false);
                rows.Add(row with { Label = label });
            }

            result = result with { Data = rows };
        }

        var message = await messages.TranslateAsync("controllingApi.message.variance", "Variance analysis", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Walks from the budget margin of "budget_id" to the actual margin.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("waterfall", Name = "analytics.variance.waterfall")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<WaterfallDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Waterfall(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetVarianceWaterfallQuery(ControllingBudgetPayload.Variance(Request.Query)), cancellationToken).ConfigureAwait(false);
        var steps = new List<BridgeStepDto>(result.Steps.Count);
        foreach (var step in result.Steps)
        {
            var label = await messages.TranslateAsync($"controllingApi.waterfall.{step.Key}", step.Label, cancellationToken).ConfigureAwait(false);
            steps.Add(step with { Label = label });
        }

        var message = await messages.TranslateAsync("controllingApi.message.variance_waterfall", "Margin bridge", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result with { Steps = steps }, message));
    }
}
