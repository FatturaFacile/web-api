// <copyright file="AdminUserTenantAccessController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Platform.Admin;
using FatturaFacile.Application.Responses;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Platform administration of who can access which company: assignable roles and modules, users, companies and the
/// membership of a user in a company (Laravel "Admin\UserTenantAccessController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/admin")]
[Produces("application/json")]
[Authorize(Policy = AuthorizationPolicies.PlatformAdmin)]
public sealed class AdminUserTenantAccessController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the roles that can be assigned, the modules whose access can be configured and the access levels.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The options.</returns>
    [HttpGet("access-options", Name = "admin.access-options")]
    [ProducesResponseType<ApiResponse<AccessOptionsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Options(CancellationToken cancellationToken)
    {
        var options = await mediator.Send(new GetAccessOptionsQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(options, await messages.TranslateAsync("admin.messages.access_options_retrieved", "Access options retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Lists the users, filtered by "search" (name or e-mail) and paged with "page" and "per_page" (1 to 100, default 25).
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The users with pagination meta.</returns>
    [HttpGet("users", Name = "admin.users.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AdminUserDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Users([FromServices] IValidator<ListAdminUsersQuery> validator, CancellationToken cancellationToken)
    {
        var fields = Request.Query.ToJsonObject();
        var reader = new JsonFieldReader();
        var query = new ListAdminUsersQuery(reader.ReadString(fields, "search").Value, reader.ReadInt(fields, "page").Value, reader.ReadInt(fields, "per_page").Value);
        var page = await mediator.Send(await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(page, await messages.TranslateAsync("admin.messages.users_retrieved", "Users retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Lists the companies, filtered by "search" (name) and paged with "page" and "per_page" (1 to 100, default 50).
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The companies.</returns>
    [HttpGet("tenants", Name = "admin.tenants.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AdminTenantDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Tenants([FromServices] IValidator<ListAdminTenantsQuery> validator, CancellationToken cancellationToken)
    {
        var fields = Request.Query.ToJsonObject();
        var reader = new JsonFieldReader();
        var query = new ListAdminTenantsQuery(reader.ReadString(fields, "search").Value, reader.ReadInt(fields, "page").Value, reader.ReadInt(fields, "per_page").Value);
        var page = await mediator.Send(await reader.EnsureTypesAsync(query, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page.Items, await messages.TranslateAsync("admin.messages.tenants_retrieved", "Tenants retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Lists the companies a user can access, with the role and the module levels.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The access of the user to each company.</returns>
    [HttpGet("users/{userId:guid}/tenants", Name = "admin.users.tenants.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UserTenantAccessDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UserTenants(Guid userId, CancellationToken cancellationToken)
    {
        var access = await mediator.Send(new ListUserTenantAccessQuery(userId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(access, await messages.TranslateAsync("admin.messages.tenant_access_retrieved", "Tenant access retrieved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Grants a user access to a company or changes it ("role", "custom_role_id", "modules" as module to level map).
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The access of the user to each company.</returns>
    [HttpPut("users/{userId:guid}/tenants/{tenantId:guid}", Name = "admin.users.tenants.update")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UserTenantAccessDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveUserTenant(Guid userId, Guid tenantId, [FromBody] JsonElement body, [FromServices] IValidator<SaveUserTenantAccessCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveUserTenantAccessCommand(userId, tenantId)
        {
            Role = reader.ReadString(body, "role"),
            CustomRoleId = reader.ReadGuid(body, "custom_role_id"),
            Modules = reader.ReadStringMap(body, "modules"),
        };
        var access = await mediator.Send(await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(access, await messages.TranslateAsync("admin.messages.tenant_access_saved", "Tenant access saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Removes the access of a user to a company.
    /// </summary>
    /// <param name="userId">The user.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The remaining access of the user.</returns>
    [HttpDelete("users/{userId:guid}/tenants/{tenantId:guid}", Name = "admin.users.tenants.destroy")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<UserTenantAccessDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RemoveUserTenant(Guid userId, Guid tenantId, CancellationToken cancellationToken)
    {
        var access = await mediator.Send(new RemoveUserTenantAccessCommand(userId, tenantId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(access, await messages.TranslateAsync("admin.messages.tenant_access_removed", "Tenant access removed", cancellationToken).ConfigureAwait(false)));
    }
}
