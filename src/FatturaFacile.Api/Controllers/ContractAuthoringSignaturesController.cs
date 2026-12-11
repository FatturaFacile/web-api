// <copyright file="ContractAuthoringSignaturesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ContractAuthoring;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Signatures;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The e-signature requests of the contract authoring, module "contracts" (Laravel "SignatureRequestController"): the signers
/// in order, the provider and the audit trail, with sending, signing, declining and cancelling.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contract-authoring")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContractAuthoringSignaturesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>Lists the names of the e-signature providers that can be used.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The provider names.</returns>
    [HttpGet("signature-providers", Name = "contract-authoring.signature-providers.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<string>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Providers(CancellationToken cancellationToken)
    {
        var providers = await mediator.Send(new ListContractSignatureProvidersQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.signature_providers_retrieved", "Signature providers", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(providers, message));
    }

    /// <summary>Lists the e-signature requests of a contract with their signers, the latest first.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The requests.</returns>
    [HttpGet("contracts/{kind:" + ContractKinds.RoutePattern + "}/{id:guid}/signature-requests", Name = "contract-authoring.signature-requests.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContractSignatureRequestDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(string kind, Guid id, CancellationToken cancellationToken)
    {
        var requests = await mediator.Send(new ListContractSignatureRequestsQuery(kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.signature_requests_retrieved", "Signature requests", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(requests, message));
    }

    /// <summary>
    /// Prepares an e-signature request for a version of the contract text. The request starts as a draft; a version that has a
    /// request that is still running answers 422. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The version, the provider, the order, the expiry and the signers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the request.</returns>
    [HttpPost("contracts/{kind:" + ContractKinds.RoutePattern + "}/{id:guid}/signature-requests", Name = "contract-authoring.signature-requests.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractSignatureRequestDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(string kind, Guid id, [FromBody] CreateContractSignatureRequestCommand body, CancellationToken cancellationToken)
    {
        var created = await mediator.Send(ContractAuthoringBinding.With(body, kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.signature_request_created", "Signature request created", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(created, message));
    }

    /// <summary>Shows an e-signature request with its signers and its audit trail. Signing tokens are never part of it.</summary>
    /// <param name="id">The identifier of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpGet("signature-requests/{id:guid}", Name = "contract-authoring.signature-requests.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ContractSignatureRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var request = await mediator.Send(new GetContractSignatureRequestQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.signature_request_retrieved", "Signature request", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(request, message));
    }

    /// <summary>
    /// Hands a draft request to its provider. With the built-in provider the answer carries one personal signing token for each
    /// signer, by signer identifier, shown only once; only its hash is stored. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The identifier of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sent request and the signing tokens.</returns>
    [HttpPost("signature-requests/{id:guid}/send", Name = "contract-authoring.signature-requests.send")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractSignatureSendResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Send(Guid id, CancellationToken cancellationToken)
    {
        var sent = await mediator.Send(new SendContractSignatureRequestCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.signature_request_sent", "Signature request sent", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(sent, message));
    }

    /// <summary>
    /// Records the signature of the signer who holds the personal token. A sequential request needs the signers before to sign first
    /// and the last signature completes the request. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The identifier of the request.</param>
    /// <param name="body">The personal signing token.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpPost("signature-requests/{id:guid}/sign", Name = "contract-authoring.signature-requests.sign")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractSignatureRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sign(Guid id, [FromBody] SignContractSignatureRequestCommand body, CancellationToken cancellationToken)
    {
        var signed = await mediator.Send(ContractAuthoringBinding.With(body, id, HttpContext.Connection.RemoteIpAddress?.ToString()), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.signature_request_signed", "Signature recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(signed, message));
    }

    /// <summary>
    /// Records the refusal of the signer who holds the personal token; the request ends declined. Send an "Idempotency-Key" header
    /// to make retries safe.
    /// </summary>
    /// <param name="id">The identifier of the request.</param>
    /// <param name="body">The personal signing token and the reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    [HttpPost("signature-requests/{id:guid}/decline", Name = "contract-authoring.signature-requests.decline")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractSignatureRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Decline(Guid id, [FromBody] DeclineContractSignatureRequestCommand body, CancellationToken cancellationToken)
    {
        var declined = await mediator.Send(ContractAuthoringBinding.With(body, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.signature_request_declined", "Refusal recorded", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(declined, message));
    }

    /// <summary>Cancels a draft or sent request; a closed request answers 422. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The identifier of the request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The cancelled request.</returns>
    [HttpPost("signature-requests/{id:guid}/cancel", Name = "contract-authoring.signature-requests.cancel")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractSignatureRequestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var cancelled = await mediator.Send(new CancelContractSignatureRequestCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.signature_request_cancelled", "Signature request cancelled", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(cancelled, message));
    }
}
