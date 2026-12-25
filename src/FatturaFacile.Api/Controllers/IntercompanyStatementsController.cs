// <copyright file="IntercompanyStatementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Intercompany;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Intercompany;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The consolidated reporting of a run: the schedules of non-controlling interests and shareholdings, the statements in a reporting
/// standard, the cash flow and the consolidated packages. The user must reach every entity of the group.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/intercompany")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntercompanyStatementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "intercompany";
    private const string CsrfCategory = "Security";
    private const string CsrfRule = "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)";
    private const string CsrfReason = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.";

    /// <summary>The schedule of non-controlling interests of a run.</summary>
    /// <param name="runId">The consolidation run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{runId:guid}/nci-schedule", Name = "intercompany.runs.nci")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyNciScheduleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> NciSchedule(Guid runId, CancellationToken cancellationToken) =>
        LoadedAsync(new GetIntercompanyNciScheduleQuery(runId), "loaded", cancellationToken);

    /// <summary>The shareholdings and scope of consolidation of a run.</summary>
    /// <param name="runId">The consolidation run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{runId:guid}/shareholdings", Name = "intercompany.runs.shareholdings")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyShareholdingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Shareholdings(Guid runId, CancellationToken cancellationToken) =>
        LoadedAsync(new GetIntercompanyShareholdingsQuery(runId), "loaded", cancellationToken);

    /// <summary>The consolidated statements of a run ("standard" and "statement" filters).</summary>
    /// <param name="runId">The consolidation run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{runId:guid}/statements", Name = "intercompany.runs.statements")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyStatementsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Statements(Guid runId, CancellationToken cancellationToken) =>
        LoadedAsync(IntercompanyPayload.Statements(runId, Request.Query), "loaded", cancellationToken);

    /// <summary>The consolidated cash flow statement of a run.</summary>
    /// <param name="runId">The consolidation run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{runId:guid}/cash-flow", Name = "intercompany.runs.cash-flow")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyCashFlowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> CashFlow(Guid runId, CancellationToken cancellationToken) =>
        LoadedAsync(IntercompanyPayload.CashFlow(runId, Request.Query), "loaded", cancellationToken);

    /// <summary>The consolidated packages of a run.</summary>
    /// <param name="runId">The consolidation run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("runs/{runId:guid}/packages", Name = "intercompany.runs.packages.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<IntercompanyPackageDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Packages(Guid runId, CancellationToken cancellationToken) =>
        LoadedAsync(new ListIntercompanyPackagesQuery(runId), "listed", cancellationToken);

    /// <summary>Generates the consolidated package of a run. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="runId">The consolidation run.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("runs/{runId:guid}/packages", Name = "intercompany.runs.packages.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyPackageDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(CsrfCategory, CsrfRule, Justification = CsrfReason)]
    public async Task<IActionResult> GeneratePackage(Guid runId, [FromBody] JsonElement body, [FromServices] IValidator<GenerateIntercompanyPackageCommand> validator, CancellationToken cancellationToken)
    {
        var command = await IntercompanyPayload.PackageAsync(runId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync("packageGenerated", "Package generated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>A consolidated package with its payload.</summary>
    /// <param name="id">The package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("packages/{id:guid}", Name = "intercompany.packages.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IntercompanyPackageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public Task<IActionResult> Package(Guid id, CancellationToken cancellationToken) =>
        LoadedAsync(new GetIntercompanyPackageQuery(id), "loaded", cancellationToken);

    /// <summary>Downloads a consolidated package: "format" is json (default), csv or xlsx.</summary>
    /// <param name="id">The package.</param>
    /// <param name="format">The file format.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("packages/{id:guid}/download", Name = "intercompany.packages.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, [FromQuery] string? format, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadIntercompanyPackageQuery(id, format), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private async Task<IActionResult> LoadedAsync<T>(IRequest<T> request, string key, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await MessageAsync(key, "Data loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private Task<string> MessageAsync(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("intercompany.message." + key, fallback, cancellationToken);
}
