// <copyright file="ContractRegisterDocumentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ContractRegister;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.ContractRegister.Documents;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The attachments of a contract of the register, module "contracts" (Laravel "ContractDocumentController"): documents of the document
/// management module linked to the contract. The files, their versions, retention and audit trail stay in that module; a contract
/// only lists, links and unlinks them. The document management module is not ported, so no document can be attached yet
/// (<see cref="PendingContractDocumentLibrary"/>).
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contract-register/{kind:" + ContractKinds.RoutePattern + "}/{id:guid}/documents")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContractRegisterDocumentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>Lists the documents attached to a contract.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents, newest first.</returns>
    [HttpGet("", Name = "contract-register.documents.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContractDocumentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Index(string kind, Guid id, CancellationToken cancellationToken)
    {
        var documents = await mediator.Send(new ListContractDocumentsQuery(kind, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.documents_retrieved", "Contract documents", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(documents, message));
    }

    /// <summary>
    /// Attaches a document of the document library to the contract (upload it there first); attaching twice changes nothing. A
    /// document the library does not know answers 422. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The "document_id".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the document.</returns>
    [HttpPost("", Name = "contract-register.documents.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractDocumentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store(string kind, Guid id, [FromBody] JsonElement body, [FromServices] IValidator<AttachContractDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ContractRegisterPayload.AttachDocumentAsync(kind, id, body, validator, cancellationToken).ConfigureAwait(false);
        var document = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.document_attached", "Document attached", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(document, message));
    }

    /// <summary>
    /// Removes the attachment; the document itself, its versions and its retention stay in the library. Send an "Idempotency-Key"
    /// header to make retries safe.
    /// </summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="documentId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer with a message.</returns>
    [HttpDelete("{documentId:guid}", Name = "contract-register.documents.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(string kind, Guid id, Guid documentId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DetachContractDocumentCommand(kind, id, documentId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_register.messages.document_detached", "Document detached", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }
}
