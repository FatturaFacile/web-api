// <copyright file="IdentityRolesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Iam.Roles;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Roles, their rules and field policies, assignments and the permissions of the signed-in member.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class IdentityRolesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the permission catalogue.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settings/permissions/catalog", Name = "api.v1.iam.catalog")]
    [ProducesResponseType<ApiResponse<PermissionCatalogDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Catalog(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPermissionCatalogQuery(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "iam.roles.catalog", "Permission catalogue loaded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows what the signed-in member holds.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("profile/permissions", Name = "api.v1.iam.profile.permissions")]
    [ProducesResponseType<ApiResponse<ProfilePermissionsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ProfilePermissions(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetProfilePermissionsQuery(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "iam.roles.permissions", "Permissions loaded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the roles.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settings/roles", Name = "api.v1.iam.roles.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RoleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListRolesQuery(), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "iam.roles.listed", "Roles loaded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Shows a role; "ETag" carries its version.</summary>
    /// <param name="role">The role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settings/roles/{role:guid}", Name = "api.v1.iam.roles.show")]
    [ProducesResponseType<ApiResponse<RoleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid role, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRoleQuery(role, RoleParts.All), cancellationToken).ConfigureAwait(false);
        Response.Headers.ETag = $"\"{result.Version}\"";
        return await AnswerAsync(result, "iam.roles.loaded", "Role loaded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a custom role.</summary>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("settings/roles", Name = "api.v1.iam.roles.store")]
    [ProducesResponseType<ApiResponse<RoleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create([FromBody] RoleInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CreateRoleCommand(input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "iam.roles.created", "Role created.", StatusCodes.Status201Created, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Changes a custom role; "If-Match" with a stale version answers 412.</summary>
    /// <param name="role">The role.</param>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("settings/roles/{role:guid}", Name = "api.v1.iam.roles.update")]
    [ProducesResponseType<ApiResponse<RoleDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status412PreconditionFailed)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid role, [FromBody] RoleInput input, CancellationToken cancellationToken)
    {
        var expected = Request.Headers.IfMatch.ToString().Trim('"');
        var result = await mediator.Send(new UpdateRoleCommand(role, input, expected), cancellationToken).ConfigureAwait(false);
        return result is null
            ? Problem(detail: "The role changed since you loaded it.", statusCode: StatusCodes.Status412PreconditionFailed, title: "Precondition Failed")
            : await AnswerAsync(result, "iam.roles.updated", "Role updated.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes an unassigned custom role.</summary>
    /// <param name="role">The role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("settings/roles/{role:guid}", Name = "api.v1.iam.roles.destroy")]
    [ProducesResponseType<ApiResponse<bool>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Delete(Guid role, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new DeleteRoleCommand(role), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "iam.roles.deleted", "Role deleted.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Clones a role.</summary>
    /// <param name="role">The role.</param>
    /// <param name="input">The body with the name of the copy.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("settings/roles/{role:guid}/clone", Name = "api.v1.iam.roles.clone")]
    [ProducesResponseType<ApiResponse<RoleDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Clone(Guid role, [FromBody] RoleInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CloneRoleCommand(role, input?.Name ?? string.Empty), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "iam.roles.cloned", "Role cloned.", StatusCodes.Status201Created, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the attribute-based rules of a role.</summary>
    /// <param name="role">The role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settings/roles/{role:guid}/abac-rules", Name = "api.v1.iam.roles.abac.show")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RoleAbacRuleDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AbacRules(Guid role, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRoleQuery(role, RoleParts.AbacRules), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result.AbacRules, "iam.roles.abac_loaded", "ABAC rules loaded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Replaces the attribute-based rules of a custom role.</summary>
    /// <param name="role">The role.</param>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("settings/roles/{role:guid}/abac-rules", Name = "api.v1.iam.roles.abac.update")]
    [ProducesResponseType<ApiResponse<bool>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SaveAbacRules(Guid role, [FromBody] AbacRulesInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveRoleAbacRulesCommand(role, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "iam.roles.abac_saved", "ABAC rules saved.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the field policies of a role.</summary>
    /// <param name="role">The role.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("settings/roles/{role:guid}/field-policies", Name = "api.v1.iam.roles.fields.show")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<RoleFieldPolicyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FieldPolicies(Guid role, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetRoleQuery(role, RoleParts.FieldPolicies), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result.FieldPolicies, "iam.roles.field_policies_loaded", "Field policies loaded.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Replaces the field policies of a custom role.</summary>
    /// <param name="role">The role.</param>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("settings/roles/{role:guid}/field-policies", Name = "api.v1.iam.roles.fields.update")]
    [ProducesResponseType<ApiResponse<bool>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> SaveFieldPolicies(Guid role, [FromBody] FieldPoliciesInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveRoleFieldPoliciesCommand(role, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "iam.roles.field_policies_saved", "Field policies saved.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Replaces the roles of a member.</summary>
    /// <param name="user">The member.</param>
    /// <param name="input">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("settings/users/{user:guid}/roles", Name = "api.v1.iam.users.roles")]
    [ProducesResponseType<ApiResponse<bool>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Assign(Guid user, [FromBody] AssignRolesInput input, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AssignUserRolesCommand(user, input), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "iam.roles.assigned", "Roles assigned.", StatusCodes.Status200OK, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> AnswerAsync<T>(T data, string key, string fallback, int status, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(data, message));
    }
}
