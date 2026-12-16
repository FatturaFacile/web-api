// <copyright file="ControllingFinancialKpisController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Controlling;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Controlling.Kpis;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The working capital ratios (DSO, DPO, CCN, inventory turnover, DIO, CCC) and their monthly snapshots, module "controlling".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/analytics/financial-kpis")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ControllingFinancialKpisController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "controlling";

    /// <summary>Gets the ratios with their history; "as_of" is the last date to consider and "months" the length of the history (1 to 36, 12 by default).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "analytics.financial-kpis")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FinancialKpisDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFinancialKpisQuery(ControllingPayload.Value(Request.Query, "as_of"), ControllingPayload.Value(Request.Query, "months")), cancellationToken).ConfigureAwait(false);
        var formulas = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (key, text) in result.Formulas)
        {
            formulas[key] = await messages.TranslateAsync("controllingApi.formula." + key, text, cancellationToken).ConfigureAwait(false);
        }

        var message = await messages.TranslateAsync("controllingApi.message.financial_kpis", "Financial indicators", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result with { Formulas = formulas }, message));
    }

    /// <summary>Stores the snapshot of a date, computed from the books ("mode" compute, the default) or entered by hand (manual). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("snapshots", Name = "analytics.financial-kpis.snapshots")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FinancialSnapshotDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Snapshot([FromBody] JsonElement body, [FromServices] IValidator<CreateFinancialSnapshotCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ControllingPayload.SnapshotAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("controllingApi.message.financial_snapshot_saved", "Financial snapshot saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
