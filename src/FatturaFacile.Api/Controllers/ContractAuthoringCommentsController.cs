// <copyright file="ContractAuthoringCommentsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ContractAuthoring.Comments;
using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The review comments of the contract authoring, module "contracts" (Laravel "DocumentVersionController@resolveComment").
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/contract-authoring/contract-comments")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ContractAuthoringCommentsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = ClmClauseTemplatesController.Module;

    /// <summary>
    /// Marks a review comment as resolved; a comment that is resolved already answers 422. Send an "Idempotency-Key" header
    /// to make retries safe.
    /// </summary>
    /// <param name="id">The comment.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resolved comment.</returns>
    [HttpPost("{id:guid}/resolve", Name = "contract-authoring.comments.resolve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ContractCommentDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Resolve(Guid id, CancellationToken cancellationToken)
    {
        var comment = await mediator.Send(new ResolveContractCommentCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("contract_authoring.messages.comment_resolved", "Comment resolved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(comment, message));
    }
}
