// <copyright file="ScimSettingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Iam.Scim;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The SCIM provisioning settings of the active tenant (module "system"): the bearer token that identity providers
/// use, the mapping of their groups to tenant roles and the provisioning log.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/security/scim")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ScimSettingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// The module guarding the SCIM settings.
    /// </summary>
    public const string Module = "system";

    /// <summary>
    /// Gets the provisioning state: whether a token is active, its hint and expiry, and the sync summary.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state.</returns>
    [HttpGet(Name = "settings.security.scim.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ScimStatusDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Show(CancellationToken cancellationToken)
    {
        var status = await mediator.Send(new GetScimStatusQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(status, await Text("iam.scim.status", "SCIM provisioning state retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Issues a new bearer token (shown once) and revokes the previous ones. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="body">The optional "expires_in_days".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plain token, hint and expiry.</returns>
    [HttpPost("token", Name = "settings.security.scim.rotate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScimTokenSecretDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Rotate([FromBody(EmptyBodyBehavior = Microsoft.AspNetCore.Mvc.ModelBinding.EmptyBodyBehavior.Allow)] JsonElement body, [FromServices] IValidator<RotateScimTokenCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var days = body.ValueKind == JsonValueKind.Object ? reader.ReadInt(body, "expires_in_days").Value : null;
        var command = await reader.EnsureTypesAsync(new RotateScimTokenCommand(days), validator, cancellationToken).ConfigureAwait(false);
        var token = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(token, await Text("iam.scim.token_rotated", "SCIM token rotated. Store it now: it is not shown again.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Revokes the active bearer tokens.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("token", Name = "settings.security.scim.revoke")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Revoke(CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RevokeScimTokenCommand(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await Text("iam.scim.token_revoked", "SCIM token revoked.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Lists the group mappings.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mappings.</returns>
    [HttpGet("group-mappings", Name = "settings.security.scim.group-mappings.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ScimGroupMappingDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Mappings(CancellationToken cancellationToken)
    {
        var mappings = await mediator.Send(new ListScimGroupMappingsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(mappings, await Text("iam.scim.mappings_listed", "SCIM group mappings retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Creates or updates a group mapping (201 when created, 200 when updated).
    /// </summary>
    /// <param name="body">The "group_name" and "role".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mapping.</returns>
    [HttpPut("group-mappings", Name = "settings.security.scim.group-mappings.upsert")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ScimGroupMappingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<ScimGroupMappingDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Upsert([FromBody] JsonElement body, [FromServices] IValidator<UpsertScimGroupMappingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpsertScimGroupMappingCommand(reader.ReadString(body, "group_name").Value, reader.ReadString(body, "role").Value);
        var result = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await Text("iam.scim.mapping_saved", "SCIM group mapping saved.", cancellationToken).ConfigureAwait(false);
        return StatusCode(result.Created ? StatusCodes.Status201Created : StatusCodes.Status200OK, ApiResponse.Success(result.Mapping, message));
    }

    /// <summary>
    /// Removes a group mapping.
    /// </summary>
    /// <param name="id">The mapping identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("group-mappings/{id:guid}", Name = "settings.security.scim.group-mappings.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteScimGroupMappingCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, await Text("iam.scim.mapping_removed", "SCIM group mapping removed.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Lists the provisioning log, newest first.
    /// </summary>
    /// <param name="resource">Only "user" or "group".</param>
    /// <param name="status">Only "success" or "failure".</param>
    /// <param name="operation">Only create, replace, patch or delete.</param>
    /// <param name="page">The page, from 1.</param>
    /// <param name="perPage">The page size, 5 to 100.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page of entries.</returns>
    [HttpGet("logs", Name = "settings.security.scim.logs")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ScimLogPage>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Logs(
        [FromQuery] string? resource,
        [FromQuery] string? status,
        [FromQuery] string? operation,
        [FromQuery] int page = 1,
        [FromQuery(Name = "per_page")] int perPage = 25,
        CancellationToken cancellationToken = default)
    {
        var result = await mediator.Send(new ListScimLogsQuery(resource, status, operation, page, perPage), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, await Text("iam.scim.logs_listed", "SCIM provisioning log retrieved successfully.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> Text(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync(key, fallback, cancellationToken);
}
