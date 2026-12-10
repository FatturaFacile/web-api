// <copyright file="ClmContractsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Clm;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Clm.Contracts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The contracts of the contract lifecycle management, module "contracts" (Laravel "ClmContractController"): the register, the
/// 360 degree view, the versions, the e-signature workflow with the second signature of Articles 1341 and 1342 of the Italian
/// Civil Code, the termination notice, the renewal with indexation and the cancellation notice radar.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/clm/contracts")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ClmContractsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>
    /// Lists the contracts as a grid page, the nearest notice deadline first. The legacy filters narrow the list.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of contracts, or the distinct values of a column.</returns>
    [HttpGet("", Name = "clm.contracts.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ClmContractDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = Request.Query;
        var filter = new ClmContractFilter
        {
            Status = query["status"],
            Category = query["category"],
            CounterpartyType = query["counterparty_type"],
            CounterpartyId = ClmQuery.Id(query["counterparty_id"]),
            LegalEntityId = ClmQuery.Id(query["legal_entity_id"]),
            Currency = query["currency"],
            IndexationRule = query["indexation_rule"],
            GoverningLaw = query["governing_law"],
            RadarBucket = query["radar_bucket"],
            DeadlineWithinDays = ClmQuery.Number(query["deadline_within_days"]),
            RequiresDoubleSignatureArt1341 = ClmQuery.Flag(query["requires_double_signature_art_1341"]),
            Search = query["search"],
        };
        var result = await mediator.Send(new ListClmContractsQuery(GridRequestReader.Read(Request.Query), filter), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("clm.messages.contracts_retrieved", "CLM Contracts", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Drafts a contract from clause templates and custom clauses; the number is generated when absent. Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the contract.</returns>
    [HttpPost("", Name = "clm.contracts.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmContractDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<DraftClmContractCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ClmPayload.DraftAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var contract = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.contract_drafted", "Contract drafted", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(contract, message));
    }

    /// <summary>
    /// Draws the cancellation notice radar: the contracts whose notice deadline is within 30, 60 or 90 days or has passed.
    /// </summary>
    /// <param name="asOf">The day to draw the radar for; today when absent.</param>
    /// <param name="legalEntityId">The legal entity to keep.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The radar.</returns>
    [HttpGet("cancellation-radar", Name = "clm.contracts.cancellation-radar")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ClmRadarDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CancellationRadar(
        [FromQuery(Name = "as_of")] string? asOf,
        [FromQuery(Name = "legal_entity_id")] string? legalEntityId,
        CancellationToken cancellationToken)
    {
        var radar = await mediator.Send(new GetClmCancellationRadarQuery(ClmQuery.Day(asOf), ClmQuery.Id(legalEntityId)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.cancellation_radar", "Cancellation Radar", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(radar, message));
    }

    /// <summary>Shows the 360 degree view of a contract.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract with its related rows, the days left to the notice deadline and the financial summary.</returns>
    [HttpGet("{id:guid}", Name = "clm.contracts.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ClmContractDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var detail = await mediator.Send(new GetClmContractQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.contract_retrieved", "Contract detail", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(detail, message));
    }

    /// <summary>
    /// Changes a contract: only the fields that are sent change, sent clauses replace the stored ones and a new version
    /// records the change. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved contract.</returns>
    [HttpPut("{id:guid}", Name = "clm.contracts.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateClmContractCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ClmPayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var contract = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.contract_updated", "Contract updated", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>Records a manual version snapshot of a contract. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The change summary, the changes and the document file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the version.</returns>
    [HttpPost("{id:guid}/versions", Name = "clm.contracts.versions.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmVersionDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreVersion(Guid id, [FromBody] CreateClmVersionCommand body, CancellationToken cancellationToken)
    {
        var version = await mediator.Send(ClmCommandBinding.With(body, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.version_recorded", "Version recorded", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(version, message));
    }

    /// <summary>
    /// Sends a draft contract for e-signature and opens its signature workflow. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The signer and the jurisdiction.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The signature workflow.</returns>
    [HttpPost("{id:guid}/send-signature", Name = "clm.contracts.send-signature")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmSignatureWorkflowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SendForSignature(Guid id, [FromBody] SendClmContractForSignatureCommand body, CancellationToken cancellationToken)
    {
        var workflow = await mediator.Send(ClmCommandBinding.With(body, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.sent_for_signature", "Sent for e-signature", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(workflow, message));
    }

    /// <summary>Records the primary electronic signature. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The name of the signer, which may be left out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The signature workflow.</returns>
    [HttpPost("{id:guid}/signatures/primary", Name = "clm.contracts.signatures.primary")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmSignatureWorkflowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SignPrimary(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SignClmContractPrimaryCommand? body, CancellationToken cancellationToken)
    {
        var workflow = await mediator.Send((body ?? new SignClmContractPrimaryCommand(id, SignerName: null)) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.primary_signature_recorded", "Primary signature recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(workflow, message));
    }

    /// <summary>
    /// Records the distinct second signature that specifically approves the onerous clauses (Articles 1341 and 1342 of the
    /// Italian Civil Code). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The approved clauses and the written confirmation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The signature workflow.</returns>
    [HttpPost("{id:guid}/signatures/double-art-1341", Name = "clm.contracts.signatures.double-art-1341")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmSignatureWorkflowDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SignDoubleArt1341(Guid id, [FromBody] SignClmContractDoubleArt1341Command body, CancellationToken cancellationToken)
    {
        var workflow = await mediator.Send(ClmCommandBinding.With(body, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.double_signature_recorded", "Art. 1341 double signature recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(workflow, message));
    }

    /// <summary>Records the formal termination notice ("disdetta"). Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The notice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contract after the notice.</returns>
    [HttpPost("{id:guid}/termination-notice", Name = "clm.contracts.termination-notice")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RecordTerminationNotice(Guid id, [FromBody] RecordClmTerminationNoticeCommand body, CancellationToken cancellationToken)
    {
        var contract = await mediator.Send(ClmCommandBinding.With(body, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.termination_notice_recorded", "Termination notice recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }

    /// <summary>Renews a contract for a new term and indexes its value. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The contract.</param>
    /// <param name="body">The new end date and the percentage, which may be left out.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The renewed contract.</returns>
    [HttpPost("{id:guid}/renew-index", Name = "clm.contracts.renew-index")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ClmContractDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RenewAndIndex(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] RenewAndIndexClmContractCommand? body, CancellationToken cancellationToken)
    {
        var contract = await mediator.Send((body ?? new RenewAndIndexClmContractCommand(id, NewEndDate: null, IndexationPercentage: null)) with { Id = id }, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("clm.messages.contract_renewed", "Contract renewed and indexed", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(contract, message));
    }
}
