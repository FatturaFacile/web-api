// <copyright file="ConsolidationGroupsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The consolidation groups of the general ledger (Laravel "ConsolidationGroupController", module "ledger"): the groups with their
/// accounting policies, their members (companies with the ownership and the consolidation method), the intercompany relations between
/// members and the account mappings of the relations. Reads need the read level of the module, every change the write level. Send an
/// "Idempotency-Key" header to make retries of the writes safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/consolidation")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ConsolidationGroupsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 1000;

    /// <summary>
    /// Lists the consolidation groups with their members (grid protocol).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("groups", Name = "general-ledger.consolidation.groups.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConsolidationGroupDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListConsolidationGroupsQuery(GridRequestReader.Read(Request.Query, DefaultPerPage)), cancellationToken).ConfigureAwait(false);
        return result.IsValues ? Ok(ApiResponse.Values(result.Values!)) : Ok(ApiResponse.Paged(result.Page!));
    }

    /// <summary>
    /// Creates a consolidation group.
    /// </summary>
    /// <param name="body">The group fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The group that was created.</returns>
    [HttpPost("groups", Name = "general-ledger.consolidation.groups.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsolidationGroupDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveConsolidationGroupCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ConsolidationGroupPayload.ReadSaveAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var group = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_group_created", "Consolidation group created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(group, message));
    }

    /// <summary>
    /// Shows a consolidation group with its members and its intercompany relations.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The group.</returns>
    [HttpGet("groups/{id:guid}", Name = "general-ledger.consolidation.groups.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<ConsolidationGroupDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var group = await mediator.Send(new GetConsolidationGroupQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(group));
    }

    /// <summary>
    /// Changes the fields of a consolidation group that are sent.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="body">The fields to change.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The group.</returns>
    [HttpPut("groups/{id:guid}", Name = "general-ledger.consolidation.groups.update")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsolidationGroupDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveConsolidationGroupCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ConsolidationGroupPayload.ReadSaveAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var group = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_group_updated", "Consolidation group updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(group, message));
    }

    /// <summary>
    /// Deletes a consolidation group with its members, relations, account mappings and acquisitions.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("groups/{id:guid}", Name = "general-ledger.consolidation.groups.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteConsolidationGroupCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_group_deleted", "Consolidation group deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Adds a company to a group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="body">The member tenant, the ownership and the consolidation terms.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The group with its members.</returns>
    [HttpPost("groups/{id:guid}/members", Name = "general-ledger.consolidation.members.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsolidationGroupDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddMember(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveConsolidationMemberCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ConsolidationStructurePayload.ReadMemberAsync(id, memberId: null, body, validator, cancellationToken).ConfigureAwait(false);
        var group = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_member_added", "Member added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(group, message));
    }

    /// <summary>
    /// Replaces the terms of a member of a group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="memberId">The member identifier.</param>
    /// <param name="body">The ownership and the consolidation terms.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The group with its members.</returns>
    [HttpPut("groups/{id:guid}/members/{memberId:guid}", Name = "general-ledger.consolidation.members.update")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsolidationGroupDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateMember(Guid id, Guid memberId, [FromBody] JsonElement body, [FromServices] IValidator<SaveConsolidationMemberCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ConsolidationStructurePayload.ReadMemberAsync(id, memberId, body, validator, cancellationToken).ConfigureAwait(false);
        var group = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_member_updated", "Member updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(group, message));
    }

    /// <summary>
    /// Removes a company from a group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="memberId">The member identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("groups/{id:guid}/members/{memberId:guid}", Name = "general-ledger.consolidation.members.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveMember(Guid id, Guid memberId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new RemoveConsolidationMemberCommand(id, memberId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.consolidation_member_removed", "Member removed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Adds an intercompany relation between two members of a group.
    /// </summary>
    /// <param name="id">The group identifier.</param>
    /// <param name="body">The two companies, the tolerance, the currency and the description.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The relation.</returns>
    [HttpPost("groups/{id:guid}/relations", Name = "general-ledger.consolidation.relations.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyRelationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreRelation(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<CreateIntercompanyRelationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ConsolidationStructurePayload.ReadRelationAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var relation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.intercompany_relation_created", "Intercompany relation created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(relation, message));
    }

    /// <summary>
    /// Deletes an intercompany relation with its account mappings.
    /// </summary>
    /// <param name="relationId">The relation identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("relations/{relationId:guid}", Name = "general-ledger.consolidation.relations.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyRelation(Guid relationId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteIntercompanyRelationCommand(relationId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.intercompany_relation_deleted", "Intercompany relation deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Adds an account mapping to an intercompany relation.
    /// </summary>
    /// <param name="relationId">The relation identifier.</param>
    /// <param name="body">The mapping type and the two accounts.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The relation with its account mappings.</returns>
    [HttpPost("relations/{relationId:guid}/mappings", Name = "general-ledger.consolidation.mappings.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IntercompanyRelationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreMapping(Guid relationId, [FromBody] JsonElement body, [FromServices] IValidator<AddIntercompanyMappingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ConsolidationStructurePayload.ReadMappingAsync(relationId, body, validator, cancellationToken).ConfigureAwait(false);
        var relation = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.intercompany_mapping_added", "Mapping added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(relation, message));
    }

    /// <summary>
    /// Deletes an account mapping of an intercompany relation.
    /// </summary>
    /// <param name="mappingId">The mapping identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("mappings/{mappingId:guid}", Name = "general-ledger.consolidation.mappings.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DestroyMapping(Guid mappingId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteIntercompanyMappingCommand(mappingId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.intercompany_mapping_deleted", "Mapping deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
