// <copyright file="AssociationNonProfitController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Associations.NonProfit;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The overview of the non-profit area.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/associations/nonprofit")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AssociationNonProfitController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "associations";

    private static readonly string[] Truthy = ["1", "true", "on", "yes"];

    /// <summary>Members, dues, funds and donations of a year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("dashboard", Name = "associations.nonprofit.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<NonProfitDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dashboard([FromQuery] int? year, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetNonProfitDashboardQuery(year), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.dashboard_loaded", "Dashboard retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Creates the default categories, fee plans, family discount and fund templates.</summary>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("defaults", Name = "associations.nonprofit.defaults")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<NonProfitDefaultsDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Defaults([FromBody] ApplyAssociationNonProfitDefaultsPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return DefaultsCoreAsync(payload, cancellationToken);
    }

    /// <summary>A Swiss QR-bill without an amount for a voluntary donation.</summary>
    /// <param name="message">The message of the slip.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("donation-slip", Name = "associations.nonprofit.donation-slip")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DonationSlip([FromQuery] string? message, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDonationSlipQuery(message), cancellationToken).ConfigureAwait(false);
        return File(result.Content.ToArray(), result.ContentType, result.FileName);
    }

    /// <summary>The member register with category, household, voting right and state of the dues.</summary>
    /// <param name="search">Text in the name or email.</param>
    /// <param name="status">Only this status of the person.</param>
    /// <param name="membershipTypeId">Only people with an active membership of this category.</param>
    /// <param name="familyId">Only this household.</param>
    /// <param name="votingRights">Only people with ("1", "true") or without the voting right.</param>
    /// <param name="dues">Only this state of the dues.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The query string filters.")]
    [HttpGet("member-directory", Name = "associations.nonprofit.member-directory")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MemberDirectoryEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> MemberDirectory([FromQuery] string? search, [FromQuery] string? status, [FromQuery(Name = "membership_type_id")] Guid? membershipTypeId, [FromQuery(Name = "family_id")] Guid? familyId, [FromQuery(Name = "voting_rights")] string? votingRights, [FromQuery] string? dues, CancellationToken cancellationToken)
    {
        bool? votes = votingRights is null ? null : Truthy.Contains(votingRights, StringComparer.Ordinal);
        var filter = new MemberDirectoryFilter(search, status, membershipTypeId, familyId, votes, dues);
        var result = await mediator.Send(new ListMemberDirectoryQuery(GridRequestReader.Read(Request.Query), filter), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("associations.messages.member_directory_loaded", "Member directory retrieved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Links a person to a household, marks the head and sets the voting right.</summary>
    /// <param name="id">The person.</param>
    /// <param name="payload">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPut("members/{id:guid}/household", Name = "associations.nonprofit.members.household")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MemberHouseholdDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Household(Guid id, [FromBody] UpdateAssociationMemberHouseholdPayload payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return HouseholdCoreAsync(id, payload, cancellationToken);
    }

    private async Task<IActionResult> HouseholdCoreAsync(Guid id, UpdateAssociationMemberHouseholdPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new UpdateMemberHouseholdCommand(id, payload.FamilyIdChange, payload.IsHouseholdHeadChange, payload.VotingRightsChange), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.member_household_updated", "Household updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> DefaultsCoreAsync(ApplyAssociationNonProfitDefaultsPayload payload, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApplyNonProfitDefaultsCommand(payload.Amounts, payload.FamilyDiscountPercentage, payload.FundTemplates ?? false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("associations.messages.defaults_applied", "Defaults created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
