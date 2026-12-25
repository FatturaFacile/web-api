// <copyright file="TesseraSanitariaController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.HealthExpenses;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.HealthExpenses;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Sistema Tessera Sanitaria: settings, flagged health expenses and the yearly data export (Laravel "HealthExpenseController",
/// module "health_expenses").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/tessera-sanitaria")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class TesseraSanitariaController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "health_expenses";

    /// <summary>The settings of the tenant; the fiscal code of the owner is never returned.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settings", Name = "tessera-sanitaria.settings.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<HealthExpenseSettingDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Settings(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetHealthExpenseSettingsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Turns the flow on or off and saves the data of the subject.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("settings", Name = "tessera-sanitaria.settings.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<HealthExpenseSettingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> UpdateSettings([FromBody] JsonElement body, [FromServices] IValidator<UpdateHealthExpenseSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HealthExpensePayload.SettingsAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("settingsSaved", "Settings updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the flagged expenses, optionally of one payment "year".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("expenses", Name = "tessera-sanitaria.expenses.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<HealthExpenseDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new ListHealthExpensesQuery(reader.ReadInt("year"), reader.ReadInt("per_page"), GridRequestReader.Read(Request.Query));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await MessageAsync("listed", "List loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Flags an invoice or commercial document. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("expenses", Name = "tessera-sanitaria.expenses.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<HealthExpenseDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<FlagHealthExpenseCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HealthExpensePayload.FlagAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("flagged", "Health expense flagged.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows one flagged expense; the fiscal code of the patient is never returned.</summary>
    /// <param name="id">The expense.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("expenses/{id:guid}", Name = "tessera-sanitaria.expenses.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<HealthExpenseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetHealthExpenseQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Removes the health expense flag of a document.</summary>
    /// <param name="id">The expense.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("expenses/{id:guid}", Name = "tessera-sanitaria.expenses.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteHealthExpenseCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("removed", "Health expense flag removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Totals of the expenses paid in a "year".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("summary", Name = "tessera-sanitaria.summary")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<HealthExpenseSummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken)
    {
        var year = new QueryReader(Request.Query).ReadInt("year");
        var result = await mediator.Send(new SummarizeHealthExpensesQuery(year), cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("loaded", "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The data of the expenses paid in a "year" as JSON rows or CSV ("format"). Not the official Sistema TS file.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("export", Name = "tessera-sanitaria.export")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<HealthExpenseExportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var format = reader.ReadText("format");
        var result = await mediator.Send(new ExportHealthExpensesQuery(reader.ReadInt("year"), format), cancellationToken).ConfigureAwait(false);
        if (string.Equals(format, "csv", StringComparison.Ordinal))
        {
            Response.Headers["X-Format-Status"] = result.FormatStatus;
            var fileName = string.Create(CultureInfo.InvariantCulture, $"spese-sanitarie-{result.Year}.csv");
            return File(HealthExpenseCsv.ToBytes(result.Rows), "text/csv; charset=UTF-8", fileName);
        }

        var message = await MessageAsync("exported", "Health expense data exported.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("healthExpenses.message." + key, fallback, cancellationToken);
}
