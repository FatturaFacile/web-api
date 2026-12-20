// <copyright file="DocumentTrustDisposalController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DocumentTrust;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The disposal of the preservation packages whose retention is over.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/document-trust")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class DocumentTrustDisposalController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "document_trust";

    /// <summary>Lists the closed packages with a retention date, the first to expire first, with the reason why one cannot be disposed of yet; only_eligible keeps the ones that can.</summary>
    /// <param name="onlyEligible">True, 1, yes or on to list only the packages that can be disposed of now.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("preservation-disposal-candidates", Name = "document-trust.preservation-disposal.candidates")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DisposalCandidateDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Candidates([FromQuery(Name = "only_eligible")] string? onlyEligible, CancellationToken cancellationToken)
    {
        var only = onlyEligible is not null && new[] { "1", "true", "yes", "on" }.Contains(onlyEligible.Trim(), StringComparer.OrdinalIgnoreCase);
        var result = await mediator.Send(new ListDisposalCandidatesQuery(only), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.candidates_listed", "Disposal candidates retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the disposal proposals, newest first; status narrows them to pending, approved, rejected or executed.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("preservation-disposal-proposals", Name = "document-trust.preservation-disposal.proposals")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DisposalProposalDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Proposals(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDisposalProposalsQuery(new QueryReader(Request.Query).ReadText("status")), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.proposals_listed", "Disposal proposals retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Proposes to dispose of a closed package whose retention is over and that is under no legal hold. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body: package_id and an optional note.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("preservation-disposal-proposals", Name = "document-trust.preservation-disposal.propose")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DisposalProposalDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Propose([FromBody] JsonElement body, [FromServices] IValidator<ProposeDisposalCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DocumentTrustPayload.ProposeAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.disposal_proposed", "Disposal proposed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Approves a pending proposal (owners and administrators, never the person who proposed it).</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("preservation-disposal-proposals/{id:guid}/approve", Name = "document-trust.preservation-disposal.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DisposalProposalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<ApproveDisposalCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await DocumentTrustPayload.ApproveAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.disposal_approved", "Disposal approved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Executes an approved proposal (owners and administrators): the files of the package are destroyed and its manifest is kept.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("preservation-disposal-proposals/{id:guid}/execute", Name = "document-trust.preservation-disposal.execute")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DisposalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Execute(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ExecuteDisposalCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.disposal_executed", "Disposal executed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Rejects a pending proposal (owners and administrators).</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("preservation-disposal-proposals/{id:guid}/reject", Name = "document-trust.preservation-disposal.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<DisposalProposalDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<RejectDisposalCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await DocumentTrustPayload.RejectAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.disposal_rejected", "Disposal rejected.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the packages that were disposed of, the latest first, with the manifest hash and the files that were destroyed.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("preservation-disposals", Name = "document-trust.preservation-disposal.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<DisposalDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Disposals(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListDisposalsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.disposals_listed", "Disposal records retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Places a legal hold on a package (owners and administrators), which keeps it from being disposed of. The body needs a reason of at most 500 characters. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The package.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("preservation-packages/{id:guid}/legal-hold", Name = "document-trust.preservation-packages.hold.place")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationHoldDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PlaceHold(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PlacePreservationHoldCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DocumentTrustPayload.PlaceHoldAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.hold_placed", "Legal hold placed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Releases the legal hold of a package (owners and administrators); released is false when the package was not held.</summary>
    /// <param name="id">The package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("preservation-packages/{id:guid}/legal-hold", Name = "document-trust.preservation-packages.hold.release")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PreservationHoldReleaseDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReleaseHold(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReleasePreservationHoldCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("document_trust.message.hold_released", "Legal hold released.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
