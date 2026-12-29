// <copyright file="CertifiedMailMessagesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.CertifiedMail;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.CertifiedMail;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The certified inbox and the records its messages are about.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/certified-mail")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CertifiedMailMessagesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "certified_mail";

    /// <summary>Searches the records a message can be linked to.</summary>
    /// <param name="type">customer, supplier, employee, legal_case or project.</param>
    /// <param name="term">The text searched.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("entity-lookup", Name = "certified-mail.entities.lookup")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EntityOptionDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> EntityLookup(
        [FromQuery] string? type,
        [FromQuery(Name = "q")] string? term,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new EntityLookupQuery(type, term), cancellationToken).ConfigureAwait(false)));

    /// <summary>The certified inbox.</summary>
    /// <param name="filter">The filters and the page.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("messages", Name = "certified-mail.messages.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<MessageDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public Task<IActionResult> Index([FromQuery] CertifiedMessageFilter filter, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return IndexAsync(filter, cancellationToken);
    }

    /// <summary>One message with its proof, receipts, deadlines and attachments.</summary>
    /// <param name="id">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("messages/{id:guid}", Name = "certified-mail.messages.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<MessageDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]

    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetMessageQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Takes charge of a message, which stops the escalation.</summary>
    /// <param name="id">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("messages/{id:guid}/acknowledge", Name = "certified-mail.messages.acknowledge")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<MessageDetailDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Acknowledge(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new AcknowledgeMessageCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("certifiedMail.server.messageAcknowledged", "The message was taken in charge.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> IndexAsync(CertifiedMessageFilter filter, CancellationToken cancellationToken)
    {
        var query = new ListMessagesQuery(
            filter.AccountId,
            filter.Direction,
            filter.ProviderType,
            filter.ActCategory,
            filter.UrgencyLevel,
            filter.TriageStatus,
            filter.PreservationState,
            filter.SignatureStatus,
            filter.AssignedUserId,
            filter.LinkedEntityType,
            filter.LinkedEntityId,
            filter.DateFrom,
            filter.DateTo,
            QueryFlags.Parse(filter.Escalated) ?? false,
            QueryFlags.Parse(filter.UnverifiedSignature) ?? false,
            filter.Search,
            filter.Sort,
            CertifiedMailPaging.Page(filter.Page),
            CertifiedMailPaging.PerPage(filter.PerPage));
        return Ok(ApiResponse.Paged(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }
}
