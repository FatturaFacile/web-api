// <copyright file="SdsDeliveriesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.DangerousGoods;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.DangerousGoods;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Publication of safety data sheets and their evidentiary ledger.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SdsDeliveriesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "dangerous_goods";

    /// <summary>Previews whom a revision reaches.</summary>
    /// <param name="id">The id.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("sds-revisions/{id:guid}/audience", Name = "adr.sds.audience")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Audience(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSdsAudienceQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.loaded", "Record retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Publishes a draft revision.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("sds-revisions/{id:guid}/publish", Name = "adr.sds.publish")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Publish(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<PublishSdsRevisionCommand> validator, CancellationToken cancellationToken)
    {
        var command = await DangerousGoodsPayload.PublishAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.revision_published", "Revision published.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Pages the delivery ledger.</summary>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("sds-deliveries", Name = "adr.deliveries.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Deliveries(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var request = new ListSdsDeliveriesQuery(DangerousGoodsPayload.LedgerFilter(Request.Query), query.ReadInt("page"), query.ReadInt("per_page"));
        var page = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.listed", "Records retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(page, message));
    }

    /// <summary>Exports the delivery ledger (csv or pdf).</summary>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpGet("sds-deliveries/export", Name = "adr.deliveries.export")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var format = new QueryReader(Request.Query).ReadText("format") ?? "csv";
        var file = await mediator.Send(new ExportSdsDeliveriesQuery(DangerousGoodsPayload.LedgerFilter(Request.Query), format), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Sends a safety data sheet by hand.</summary>
    /// <param name="body">The body.</param>
    /// <param name="idempotencyKey">The optional key that makes a retry safe.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The response.</returns>
    [HttpPost("sds-deliveries/manual-send", Name = "adr.deliveries.manual-send")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    public async Task<IActionResult> ManualSend(
        [FromBody] JsonElement body,
        [FromHeader(Name = "Idempotency-Key")] string? idempotencyKey,
        [FromServices] IValidator<ManualSdsSendCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await DangerousGoodsPayload.ManualSendAsync(body, idempotencyKey, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ADR.MSG.sds_sent", "Safety data sheet processed.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(result, message));
    }
}
