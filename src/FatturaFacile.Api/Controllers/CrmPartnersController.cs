// <copyright file="CrmPartnersController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Partners;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The partner programme: tiers, partners, deal registrations and market development funds.</summary>
/// <param name="mediator">The request sender.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/crm")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CrmPartnersController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "crm";
    private const string Tier = "partner_tier";
    private const string Partner = "partner";
    private const string Deal = "deal_registration";
    private const string Fund = "mdf_fund";
    private const string Claim = "mdf_claim";

    /// <summary>Lists the tiers.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("partner-tiers")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListTiers(CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ListCrmPartnerTiersQuery(), cancellationToken).ConfigureAwait(false), "retrieved", Tier, cancellationToken).ConfigureAwait(false);

    /// <summary>Reads a tier.</summary>
    /// <param name="id">The tier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("partner-tiers/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowTier(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmPartnerTiersQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result[0], "retrieved", Tier, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a tier.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("partner-tiers")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreTier([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmPartnerTierCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Tier, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/partner-tiers/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Changes a tier.</summary>
    /// <param name="id">The tier.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("partner-tiers/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdateTier(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmPartnerTierCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Tier, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a tier.</summary>
    /// <param name="id">The tier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("partner-tiers/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyTier(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmPartnerTierCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the partners.</summary>
    /// <param name="status">The status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("partners")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListPartners([FromQuery] string? status, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ListCrmPartnersQuery(Status: status), cancellationToken).ConfigureAwait(false), "retrieved", Partner, cancellationToken).ConfigureAwait(false);

    /// <summary>Reads a partner.</summary>
    /// <param name="id">The partner.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("partners/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowPartner(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmPartnersQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result[0], "retrieved", Partner, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a partner.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("partners")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StorePartner([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmPartnerCommand>(body) with { Id = null }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Partner, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/partners/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Changes a partner.</summary>
    /// <param name="id">The partner.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("partners/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> UpdatePartner(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SaveCrmPartnerCommand>(body) with { Id = id }, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Partner, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Deletes a partner.</summary>
    /// <param name="id">The partner.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("partners/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyPartner(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmPartnerCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Recomputes the tier of every active partner.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("partners/evaluate-tiers")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> EvaluateTiers(CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new EvaluateCrmPartnerTiersCommand(), cancellationToken).ConfigureAwait(false), "updated", Partner, cancellationToken).ConfigureAwait(false);

    /// <summary>Recomputes the tier of a partner.</summary>
    /// <param name="id">The partner.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("partners/{id:guid}/evaluate-tier")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> EvaluateTier(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new EvaluateCrmPartnerTierCommand(id), cancellationToken).ConfigureAwait(false), "updated", Partner, cancellationToken).ConfigureAwait(false);

    /// <summary>Lists the deal registrations.</summary>
    /// <param name="status">The status.</param>
    /// <param name="partnerId">The partner.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("deal-registrations")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListDeals([FromQuery] string? status, [FromQuery(Name = "partner_id")] Guid? partnerId, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ListCrmDealRegistrationsQuery(Status: status, PartnerId: partnerId), cancellationToken).ConfigureAwait(false), "retrieved", Deal, cancellationToken).ConfigureAwait(false);

    /// <summary>Reads a deal registration.</summary>
    /// <param name="id">The registration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("deal-registrations/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowDeal(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmDealRegistrationsQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result[0], "retrieved", Deal, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Registers a deal.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("deal-registrations")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreDeal([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SubmitCrmDealRegistrationCommand>(body), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Deal, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/deal-registrations/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Approves a registration.</summary>
    /// <param name="id">The registration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("deal-registrations/{id:guid}/approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ApproveDeal(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new DecideCrmDealRegistrationCommand { Id = id, Decision = CrmDealStatuses.Approved }, cancellationToken).ConfigureAwait(false), "updated", Deal, cancellationToken).ConfigureAwait(false);

    /// <summary>Rejects a registration.</summary>
    /// <param name="id">The registration.</param>
    /// <param name="body">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("deal-registrations/{id:guid}/reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RejectDeal(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var command = CrmBody.Read<DecideCrmDealRegistrationCommand>(body) with { Id = id, Decision = CrmDealStatuses.Rejected };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Deal, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Marks a registration as won.</summary>
    /// <param name="id">The registration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("deal-registrations/{id:guid}/won")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> WinDeal(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new DecideCrmDealRegistrationCommand { Id = id, Decision = CrmDealStatuses.Won }, cancellationToken).ConfigureAwait(false), "updated", Deal, cancellationToken).ConfigureAwait(false);

    /// <summary>Expires the overdue registrations.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("deal-registrations/expire")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ExpireDeals(CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ExpireCrmDealRegistrationsCommand(), cancellationToken).ConfigureAwait(false), "updated", Deal, cancellationToken).ConfigureAwait(false);

    /// <summary>Lists the funds.</summary>
    /// <param name="partnerId">The partner.</param>
    /// <param name="fiscalYear">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("mdf-funds")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListFunds([FromQuery(Name = "partner_id")] Guid? partnerId, [FromQuery(Name = "fiscal_year")] int? fiscalYear, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ListCrmMdfFundsQuery(PartnerId: partnerId, FiscalYear: fiscalYear), cancellationToken).ConfigureAwait(false), "retrieved", Fund, cancellationToken).ConfigureAwait(false);

    /// <summary>Reads a fund.</summary>
    /// <param name="id">The fund.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("mdf-funds/{id:guid}")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ShowFund(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCrmMdfFundsQuery(id), cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result[0], "retrieved", Fund, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a fund.</summary>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("mdf-funds")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> StoreFund([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<CreateCrmMdfFundCommand>(body), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Fund, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/mdf-funds/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a fund.</summary>
    /// <param name="id">The fund.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("mdf-funds/{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> DestroyFund(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteCrmMdfFundCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the claims of a fund.</summary>
    /// <param name="id">The fund.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("mdf-funds/{id:guid}/claims")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListFundClaims(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ListCrmMdfClaimsQuery(FundId: id), cancellationToken).ConfigureAwait(false), "retrieved", Claim, cancellationToken).ConfigureAwait(false);

    /// <summary>Submits a claim.</summary>
    /// <param name="id">The fund.</param>
    /// <param name="body">The body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("mdf-funds/{id:guid}/claims")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> SubmitClaim(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(CrmBody.Read<SubmitCrmMdfClaimCommand>(body) with { FundId = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Claim, cancellationToken).ConfigureAwait(false);
        return Created($"/api/v1/crm/mdf-claims/{result.Id}", ApiResponse.Success(result, message));
    }

    /// <summary>Lists the claims.</summary>
    /// <param name="status">The status.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("mdf-claims")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ListClaims([FromQuery] string? status, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new ListCrmMdfClaimsQuery(Status: status), cancellationToken).ConfigureAwait(false), "retrieved", Claim, cancellationToken).ConfigureAwait(false);

    /// <summary>Approves a claim.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("mdf-claims/{id:guid}/approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ApproveClaim(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new DecideCrmMdfClaimCommand { Id = id, Decision = CrmMdfClaimStatuses.Approved }, cancellationToken).ConfigureAwait(false), "updated", Claim, cancellationToken).ConfigureAwait(false);

    /// <summary>Rejects a claim.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="body">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("mdf-claims/{id:guid}/reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RejectClaim(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var command = CrmBody.Read<DecideCrmMdfClaimCommand>(body) with { Id = id, Decision = CrmMdfClaimStatuses.Rejected };
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await AnswerAsync(result, "updated", Claim, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Marks a claim as paid.</summary>
    /// <param name="id">The claim.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("mdf-claims/{id:guid}/pay")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> PayClaim(Guid id, CancellationToken cancellationToken) =>
        await AnswerAsync(await mediator.Send(new DecideCrmMdfClaimCommand { Id = id, Decision = CrmMdfClaimStatuses.Paid }, cancellationToken).ConfigureAwait(false), "updated", Claim, cancellationToken).ConfigureAwait(false);

    private async Task<IActionResult> AnswerAsync<T>(T result, string verb, string resource, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(result, await messages.ForResourceAsync(verb, resource, cancellationToken).ConfigureAwait(false)));
}
