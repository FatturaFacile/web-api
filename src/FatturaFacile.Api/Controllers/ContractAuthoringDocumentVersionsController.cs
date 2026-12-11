// <copyright file="ContractAuthoringDocumentVersionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ContractAuthoring;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ContractAuthoring.Comments;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.ContractAuthoring.Versions;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// One version of the text of a contract and its review comments, module "contracts" (Laravel "DocumentVersionController").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contract-authoring/document-versions")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContractAuthoringDocumentVersionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>Shows one version of the text of a contract with its body.</summary>
    /// <param name="id">The identifier of the version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The version.</returns>
    [HttpGet("{id:guid}", Name = "contract-authoring.versions.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ContractDocumentVersionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var version = await mediator.Send(new GetContractVersionQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.version_retrieved", "Document version", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(version, message));
    }

    /// <summary>Lists the review comments of a version, the oldest first.</summary>
    /// <param name="id">The version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The comments.</returns>
    [HttpGet("{id:guid}/comments", Name = "contract-authoring.comments.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ContractCommentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Comments(Guid id, CancellationToken cancellationToken)
    {
        var comments = await mediator.Send(new ListContractCommentsQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.comments_retrieved", "Comments", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(comments, message));
    }

    /// <summary>
    /// Adds a review comment to a version, optionally anchored to a line. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The version.</param>
    /// <param name="body">The text and the line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the comment.</returns>
    [HttpPost("{id:guid}/comments", Name = "contract-authoring.comments.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractCommentDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddComment(Guid id, [FromBody] CreateContractCommentCommand body, CancellationToken cancellationToken)
    {
        var comment = await mediator.Send(ContractAuthoringBinding.With(body, id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.comment_created", "Comment added", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(comment, message));
    }
}
