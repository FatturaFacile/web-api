// <copyright file="CollaborationTagsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Collaboration;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Collaboration;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The shared tags of the company and their attachment to records.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(CollaborationRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CollaborationTagsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the tags of the company with how many records carry each.</summary>
    /// <param name="q">Part of the name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of tags.</returns>
    [HttpGet("tags", Name = "collaboration.tags.index")]
    [ModuleAccess(CollaborationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CollabTagDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List([FromQuery] string? q, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListTagsQuery(q, GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("collaboration.messages.tags_listed", "Tags loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a tag. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="input">The tag.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new tag.</returns>
    [HttpPost("tags", Name = "collaboration.tags.store")]
    [ModuleAccess(CollaborationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CollabTagDto>>(StatusCodes.Status201Created)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Create([FromBody] CollabTagInput input, CancellationToken cancellationToken)
    {
        var tag = await mediator.Send(new CreateTagCommand(input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration.messages.tag_created", "Tag created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(tag, message));
    }

    /// <summary>Renames or recolours a tag.</summary>
    /// <param name="id">The tag.</param>
    /// <param name="input">The changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The changed tag.</returns>
    [HttpPut("tags/{id:guid}", Name = "collaboration.tags.update")]
    [ModuleAccess(CollaborationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CollabTagDto>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Update(Guid id, [FromBody] CollabTagInput input, CancellationToken cancellationToken)
    {
        var tag = await mediator.Send(new UpdateTagCommand(id, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration.messages.tag_updated", "Tag updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(tag, message));
    }

    /// <summary>Deletes a tag and removes it from every record.</summary>
    /// <param name="id">The tag.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("tags/{id:guid}", Name = "collaboration.tags.destroy")]
    [ModuleAccess(CollaborationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteTagCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Lists the records that carry a tag, limited to the types the member may read.</summary>
    /// <param name="id">The tag.</param>
    /// <param name="type">Only this record type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>At most 200 records.</returns>
    [HttpGet("tags/{id:guid}/records", Name = "collaboration.tags.records")]
    [ModuleAccess(CollaborationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CollaborationSearchHitDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Records(Guid id, [FromQuery] string? type, CancellationToken cancellationToken)
    {
        var hits = await mediator.Send(new ListTagRecordsQuery(id, type), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration.messages.tag_records_listed", "Tagged records loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(hits, message));
    }

    /// <summary>Lists the tags of a record.</summary>
    /// <param name="type">The record type key.</param>
    /// <param name="recordId">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tags.</returns>
    [HttpGet("records/{type}/{recordId:guid}/tags", Name = "collaboration.records.tags.index")]
    [ModuleAccess(CollaborationRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CollabTagDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> RecordTags(string type, Guid recordId, CancellationToken cancellationToken)
    {
        var tags = await mediator.Send(new ListRecordTagsQuery(type, recordId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration.messages.tags_listed", "Tags loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(tags, message));
    }

    /// <summary>Attaches a tag to a record, by "tag_id" or by "name".</summary>
    /// <param name="type">The record type key.</param>
    /// <param name="recordId">The record.</param>
    /// <param name="input">The tag.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tags of the record.</returns>
    [HttpPost("records/{type}/{recordId:guid}/tags", Name = "collaboration.records.tags.attach")]
    [ModuleAccess(CollaborationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CollabTagDto>>>(StatusCodes.Status200OK)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Attach(string type, Guid recordId, [FromBody] CollabAttachTagInput input, CancellationToken cancellationToken)
    {
        var tags = await mediator.Send(new AttachRecordTagCommand(type, recordId, input), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("collaboration.messages.tag_attached", "Tag attached.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(tags, message));
    }

    /// <summary>Removes a tag from a record.</summary>
    /// <param name="type">The record type key.</param>
    /// <param name="recordId">The record.</param>
    /// <param name="tagId">The tag.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("records/{type}/{recordId:guid}/tags/{tagId:guid}", Name = "collaboration.records.tags.detach")]
    [ModuleAccess(CollaborationRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Detach(string type, Guid recordId, Guid tagId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DetachRecordTagCommand(type, recordId, tagId), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }
}
