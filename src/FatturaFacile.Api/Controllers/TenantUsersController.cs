// <copyright file="TenantUsersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Settings.Members;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The members of the active tenant (Laravel "SettingsController@users").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/users")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
public sealed class TenantUsersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "system";

    /// <summary>
    /// Lists the members, suspended ones included, ordered by name.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The members.</returns>
    [HttpGet(Name = "settings.users")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TenantMemberDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var members = await mediator.Send(new ListTenantUsersQuery(), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(members, "Tenant users retrieved"));
    }

    /// <summary>Gives an already registered account access to the company.</summary>
    /// <param name="command">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The member.</returns>
    [HttpPost(Name = "settings.users.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TenantMemberDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] AddTenantMemberCommand command, CancellationToken cancellationToken)
    {
        var userId = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var members = await mediator.Send(new ListTenantUsersQuery(), cancellationToken).ConfigureAwait(false);
        var member = members.First(m => m.Id == userId);
        var message = await messages.TranslateAsync("settings.members.added", "Member added.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(member, message));
    }

    /// <summary>Changes the role and the module levels of a member.</summary>
    /// <param name="id">The user identifier of the member.</param>
    /// <param name="command">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The member.</returns>
    [HttpPut("{id:guid}", Name = "settings.users.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TenantMemberDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTenantMemberCommand command, CancellationToken cancellationToken)
    {
        var userId = await mediator.Send(new UpdateTenantMemberCommand(id, command?.Role, command?.Modules, command?.CustomRoleId), cancellationToken).ConfigureAwait(false);
        var members = await mediator.Send(new ListTenantUsersQuery(), cancellationToken).ConfigureAwait(false);
        var member = members.First(m => m.Id == userId);
        var message = await messages.TranslateAsync("settings.members.updated", "Member updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(member, message));
    }

    /// <summary>Closes the access of a member; role and levels stay.</summary>
    /// <param name="id">The user identifier of the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The member.</returns>
    [HttpPost("{id:guid}/suspend", Name = "settings.users.suspend")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TenantMemberDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Suspend(Guid id, CancellationToken cancellationToken)
    {
        var userId = await mediator.Send(new SetMemberSuspensionCommand(id, Suspended: true), cancellationToken).ConfigureAwait(false);
        var members = await mediator.Send(new ListTenantUsersQuery(), cancellationToken).ConfigureAwait(false);
        var member = members.First(m => m.Id == userId);
        var message = await messages.TranslateAsync("settings.members.suspended", "Member suspended.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(member, message));
    }

    /// <summary>Gives a suspended member the access back.</summary>
    /// <param name="id">The user identifier of the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The member.</returns>
    [HttpPost("{id:guid}/reactivate", Name = "settings.users.reactivate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TenantMemberDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reactivate(Guid id, CancellationToken cancellationToken)
    {
        var userId = await mediator.Send(new SetMemberSuspensionCommand(id, Suspended: false), cancellationToken).ConfigureAwait(false);
        var members = await mediator.Send(new ListTenantUsersQuery(), cancellationToken).ConfigureAwait(false);
        var member = members.First(m => m.Id == userId);
        var message = await messages.TranslateAsync("settings.members.reactivated", "Member reactivated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(member, message));
    }

    /// <summary>Clears the sign-in lock of a member.</summary>
    /// <param name="id">The user identifier of the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The member.</returns>
    [HttpPost("{id:guid}/unlock", Name = "settings.users.unlock")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<TenantMemberDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Unlock(Guid id, CancellationToken cancellationToken)
    {
        var userId = await mediator.Send(new UnlockMemberCommand(id), cancellationToken).ConfigureAwait(false);
        var members = await mediator.Send(new ListTenantUsersQuery(), cancellationToken).ConfigureAwait(false);
        var member = members.First(m => m.Id == userId);
        var message = await messages.TranslateAsync("settings.members.unlocked", "Member unlocked.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(member, message));
    }

    /// <summary>Removes the access of a member to the company; the account stays.</summary>
    /// <param name="id">The user identifier of the member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty result.</returns>
    [HttpDelete("{id:guid}", Name = "settings.users.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RemoveTenantMemberCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("settings.members.removed", "Member removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
