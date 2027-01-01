// <copyright file="SupplierPortalAccessController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Access links, portal users and the activity log, module "supplier_portal".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-portal")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierPortalAccessController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The access links.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="status">active, redeemed, revoked or expired.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("magic-links", Name = "supplier-portal.magic-links.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery(Name = "supplier_id")] Guid? supplierId, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, [FromQuery] string? status, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListMagicLinksQuery(supplierId, page, perPage, status), cancellationToken).ConfigureAwait(false)));

    /// <summary>Issues an access link.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("magic-links", Name = "supplier-portal.magic-links.store")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Issue([FromBody] IssueMagicLinkInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new IssueMagicLinkCommand(input?.SupplierId ?? Guid.Empty, input?.Purpose ?? string.Empty, input?.SubjectId, input?.Email), cancellationToken).ConfigureAwait(false), StatusCodes.Status201Created).ConfigureAwait(false);

    /// <summary>Revokes an access link.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("magic-links/{id:guid}/revoke", Name = "supplier-portal.magic-links.revoke")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Revoke(Guid id, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new RevokeMagicLinkCommand(id), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>The portal users of a supplier.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("suppliers/{supplierId:guid}/portal-users", Name = "supplier-portal.portal-users.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Users(Guid supplierId, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListPortalUsersQuery(supplierId), cancellationToken).ConfigureAwait(false)));

    /// <summary>Invites a portal user.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("suppliers/{supplierId:guid}/portal-users", Name = "supplier-portal.portal-users.invite")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Invite(Guid supplierId, [FromBody] PortalUserInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new InvitePortalUserCommand(supplierId, input?.Name ?? string.Empty, input?.Email ?? string.Empty, input?.OrgRole ?? string.Empty, input?.Locale), cancellationToken).ConfigureAwait(false), StatusCodes.Status201Created).ConfigureAwait(false);

    /// <summary>Suspends a portal user.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("portal-users/{id:guid}/suspend", Name = "supplier-portal.portal-users.suspend")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Suspend(Guid id, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new ChangePortalUserCommand(id, "suspend"), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Reactivates a portal user.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("portal-users/{id:guid}/reactivate", Name = "supplier-portal.portal-users.reactivate")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reactivate(Guid id, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new ChangePortalUserCommand(id, "reactivate"), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Sends the invitation again.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("portal-users/{id:guid}/resend-invitation", Name = "supplier-portal.portal-users.resend-invitation")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resend(Guid id, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new ChangePortalUserCommand(id, "resend-invitation"), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>The activity log.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="action">The action.</param>
    /// <param name="actorType">The actor kind.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("activity-logs", Name = "supplier-portal.activity-logs.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Activity([FromQuery(Name = "supplier_id")] Guid? supplierId, [FromQuery] string? action, [FromQuery(Name = "actor_type")] string? actorType, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListSupplierActivityQuery(supplierId, action, actorType, page, perPage), cancellationToken).ConfigureAwait(false)));

    private async Task<IActionResult> SavedAsync<T>(T result, int status)
    {
        var message = await messages.TranslateAsync("supplier_portal.messages.saved", "Saved", HttpContext.RequestAborted).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(result, message));
    }
}
