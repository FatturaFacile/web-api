// <copyright file="AssociationMembersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.MemberArea;
using FatturaFacile.Application.Associations.Members;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The people of the registry.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/members")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationMembersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    /// <summary>Lists the people of the registry.</summary>
    /// <param name="status">Only this status.</param>
    /// <param name="registryTypeId">Only this registry type.</param>
    /// <param name="socialRoleId">Only this office.</param>
    /// <param name="yearId">Only this year.</param>
    /// <param name="membershipStatus">Only this membership status.</param>
    /// <param name="search">Text in the name or email.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The query string filters.")]
    [HttpGet(Name = "associations.members.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MemberDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery] string? status, [FromQuery(Name = "registry_type_id")] Guid? registryTypeId, [FromQuery(Name = "social_role_id")] Guid? socialRoleId, [FromQuery(Name = "year_id")] Guid? yearId, [FromQuery(Name = "membership_status")] string? membershipStatus, [FromQuery] string? search, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListMembersQuery(GridRequestReader.Read(Request.Query), new MemberFilter(status, registryTypeId, socialRoleId, yearId, membershipStatus, search)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.members_loaded", "People retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Registers a person.</summary>
    /// <param name="payload">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost(Name = "associations.members.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MemberDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Store([FromBody] MemberFields payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return StoreCoreAsync(payload, cancellationToken);
    }

    /// <summary>Exports the registry as CSV, without health data.</summary>
    /// <param name="status">Only this status.</param>
    /// <param name="registryTypeId">Only this registry type.</param>
    /// <param name="socialRoleId">Only this office.</param>
    /// <param name="yearId">Only this year.</param>
    /// <param name="membershipStatus">Only this membership status.</param>
    /// <param name="search">Text in the name or email.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The query string filters.")]
    [HttpGet("export", Name = "associations.members.export")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Export([FromQuery] string? status, [FromQuery(Name = "registry_type_id")] Guid? registryTypeId, [FromQuery(Name = "social_role_id")] Guid? socialRoleId, [FromQuery(Name = "year_id")] Guid? yearId, [FromQuery(Name = "membership_status")] string? membershipStatus, [FromQuery] string? search, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExportMembersCsvQuery(new MemberFilter(status, registryTypeId, socialRoleId, yearId, membershipStatus, search)), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>Shows a person with the history per year.</summary>
    /// <param name="id">The person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}", Name = "associations.members.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MemberDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMemberQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.member_loaded", "Person retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Updates a person and the linked contact.</summary>
    /// <param name="id">The person.</param>
    /// <param name="payload">The values.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("{id:guid}", Name = "associations.members.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MemberDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Update(Guid id, [FromBody] MemberFields payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return UpdateCoreAsync(id, payload, cancellationToken);
    }

    /// <summary>Removes a person from the registry.</summary>
    /// <param name="id">The person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpDelete("{id:guid}", Name = "associations.members.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        await mediator.Send(new DeleteMemberCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the authorizations of a person.</summary>
    /// <param name="id">The person.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}/authorizations", Name = "associations.members.authorizations.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<AreaAuthorizationDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Authorizations(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListStaffAuthorizationsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.authorizations_loaded", "Authorizations retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Asks the guardians of a minor for an authorization.</summary>
    /// <param name="id">The person.</param>
    /// <param name="payload">The authorization.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/authorizations", Name = "associations.members.authorizations.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AreaAuthorizationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> AuthorizationsStore(Guid id, [FromBody] RequestAuthorizationPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return AuthorizationsStoreCoreAsync(id, payload, cancellationToken);
    }

    private async Task<IActionResult> StoreCoreAsync(MemberFields payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveMemberCommand(Id: null, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.member_created", "Person registered", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> UpdateCoreAsync(Guid id, MemberFields payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SaveMemberCommand(id, payload), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.member_updated", "Person updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> AuthorizationsStoreCoreAsync(Guid id, RequestAuthorizationPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RequestAuthorizationCommand(id, payload.Title, payload.Body, payload.ValidUntil), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.authorization_requested", "Authorization requested", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
