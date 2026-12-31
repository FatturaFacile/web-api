// <copyright file="PrivacyDsarGovernanceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Privacy.Governance;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Privacy.Governance.Dsar;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Data subject access requests (Laravel "DsarController", module "system").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/privacy/dsar")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrivacyDsarGovernanceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = PrivacyBreachesGovernanceController.Module;

    /// <summary>
    /// Lists the requests, closest deadline first, with the grid protocol.
    /// </summary>
    /// <param name="status">Restricts the requests to a status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "privacy.governance.dsar.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DsarRequestDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index([FromQuery] string? status, CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query, PrivacyBreachesGovernanceController.DefaultPerPage);
        var result = await mediator.Send(new ListDsarRequestsQuery(grid, status), cancellationToken).ConfigureAwait(false);
        return Ok(GridRequestReader.ToResponse(result));
    }

    /// <summary>
    /// Registers a request. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The request fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created request.</returns>
    [HttpPost("", Name = "privacy.governance.dsar.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DsarRequestDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateDsarRequestCommand> validator, CancellationToken cancellationToken)
    {
        var payload = CreateDsarPayload.Parse(body);
        var dsar = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.dsar_created", "Data subject request registered successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(dsar, message));
    }

    /// <summary>
    /// Gets a request.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpGet("{id:guid}", Name = "privacy.governance.dsar.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<DsarRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var dsar = await mediator.Send(new GetDsarRequestQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.dsar_retrieved", "Data subject request retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dsar, message));
    }

    /// <summary>
    /// Downloads the portable data package; 409 while it is not ready.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ZIP archive.</returns>
    [HttpGet("{id:guid}/download-package", Name = "privacy.governance.dsar.download-package")]
    [ModuleAccess(Module)]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> DownloadPackage(Guid id, CancellationToken cancellationToken)
    {
        var package = await mediator.Send(new DownloadDsarPackageQuery(id), cancellationToken).ConfigureAwait(false);
        return File(package.Content, "application/zip", package.FileName);
    }

    /// <summary>
    /// Executes (or previews, with "dry_run") the erasure of an erasure request.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="dryRun">The "dry_run" query value; a JSON body with "dry_run" is read too.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("{id:guid}/execute-erasure", Name = "privacy.governance.dsar.execute-erasure")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DsarErasureResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExecuteErasure(Guid id, [FromQuery(Name = "dry_run")] string? dryRun, CancellationToken cancellationToken)
    {
        var dry = QueryFlags.Parse(dryRun) ?? await ReadDryRunFromBodyAsync(cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(new ExecuteDsarErasureCommand(id, dry), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(
            dry ? "privacy.governance.messages.dsar_erasure_previewed" : "privacy.governance.messages.dsar_erasure_executed",
            dry ? "Erasure previewed with statutory retention verification" : "Erasure executed with statutory retention verification",
            cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>
    /// Extends the deadline of a request once.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="body">The extension fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpPost("{id:guid}/extend", Name = "privacy.governance.dsar.extend")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DsarRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Extend(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ExtendDsarRequestCommand> validator, CancellationToken cancellationToken)
    {
        var payload = DsarExtensionPayload.Parse(body, id);
        var dsar = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.dsar_extended", "Data subject request deadline extended successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dsar, message));
    }

    /// <summary>
    /// Builds the portable data package of a request whose identity is verified.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpPost("{id:guid}/generate-package", Name = "privacy.governance.dsar.generate-package")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DsarRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> GeneratePackage(Guid id, CancellationToken cancellationToken)
    {
        var dsar = await mediator.Send(new GenerateDsarPackageCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.dsar_package_generated", "Data package generated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dsar, message));
    }

    /// <summary>
    /// Records the identity check of the requester.
    /// </summary>
    /// <param name="id">The request identifier.</param>
    /// <param name="body">The verification fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpPost("{id:guid}/verify-identity", Name = "privacy.governance.dsar.verify-identity")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DsarRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> VerifyIdentity(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<VerifyDsarIdentityCommand> validator, CancellationToken cancellationToken)
    {
        var payload = DsarIdentityPayload.Parse(body, id);
        var dsar = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.dsar_identity_verified", "Identity verified successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(dsar, message));
    }

    private static bool IsTruthy(JsonElement value) =>
        value.ValueKind == JsonValueKind.True || IsTruthyText(value) || IsTruthyNumber(value);

    private static bool IsTruthyText(JsonElement value) =>
        value.ValueKind == JsonValueKind.String && QueryFlags.Parse(value.GetString()) == true;

    private static bool IsTruthyNumber(JsonElement value) =>
        value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) && number == 1;

    private async Task<bool> ReadDryRunFromBodyAsync(CancellationToken cancellationToken)
    {
        // A chunked body has no declared length; only a declared empty one is known to be absent
        if (Request.ContentLength is 0 || !Request.HasJsonContentType())
        {
            return false;
        }

        try
        {
            var body = await Request.ReadFromJsonAsync<JsonElement>(cancellationToken).ConfigureAwait(false);
            return body.ValueKind == JsonValueKind.Object
                && body.TryGetProperty("dry_run", out var value)
                && IsTruthy(value);
        }
        catch (JsonException)
        {
            return false;
        }
    }
}
