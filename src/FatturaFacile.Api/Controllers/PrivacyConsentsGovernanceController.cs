// <copyright file="PrivacyConsentsGovernanceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Privacy.Governance;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Privacy.Governance.Consents;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The tamper-evident consent ledger (Laravel "ConsentLedgerController", module "system"): append only, so there is no
/// update or delete endpoint.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/privacy/consents")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PrivacyConsentsGovernanceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists the ledger, newest entry first, with the grid protocol; "meta.chain" tells whether the hash chain is intact.
    /// </summary>
    /// <param name="subjectIdentifier">Restricts the entries to the data subject with this identifier.</param>
    /// <param name="subjectEntityId">Restricts the entries to a data subject record.</param>
    /// <param name="purposeCode">Restricts the entries to a purpose.</param>
    /// <param name="consentGranted">Restricts the entries to granted or withdrawn consents.</param>
    /// <param name="policyVersion">Restricts the entries to a policy version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("", Name = "privacy.governance.consents.index")]
    [ModuleAccess(PrivacyBreachesGovernanceController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ConsentLedgerEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "subject_identifier")] string? subjectIdentifier,
        [FromQuery(Name = "subject_entity_id")] string? subjectEntityId,
        [FromQuery(Name = "purpose_code")] string? purposeCode,
        [FromQuery(Name = "consent_granted")] string? consentGranted,
        [FromQuery(Name = "policy_version")] string? policyVersion,
        CancellationToken cancellationToken)
    {
        var grid = GridRequestReader.Read(Request.Query, PrivacyBreachesGovernanceController.DefaultPerPage);
        var result = await mediator.Send(new ListConsentLedgerQuery(grid, subjectIdentifier, subjectEntityId, purposeCode, consentGranted, policyVersion), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var chain = await mediator.Send(new GetConsentChainStatusQuery(), cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(result.Page!.ToMeta(), StringComparer.Ordinal) { ["chain"] = chain };
        var message = await messages.TranslateAsync("privacy.governance.messages.consents_list", "Consent ledger retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result.Page.Items, message, meta));
    }

    /// <summary>
    /// Appends a consent or a withdrawal. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The consent fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The ledger entry.</returns>
    [HttpPost("", Name = "privacy.governance.consents.store")]
    [ModuleAccess(PrivacyBreachesGovernanceController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConsentLedgerEntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<RecordConsentCommand> validator, CancellationToken cancellationToken)
    {
        var payload = RecordConsentPayload.Parse(body, HttpContext.Connection.RemoteIpAddress?.ToString(), Request.Headers.UserAgent.ToString() is { Length: > 0 } agent ? agent : null);
        var entry = await mediator.Send(await payload.EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("privacy.governance.messages.consent_recorded", "Consent recorded successfully", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(entry, message));
    }
}
