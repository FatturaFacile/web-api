// <copyright file="EcommerceChannelsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ecommerce;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ecommerce.Channels;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The e-commerce channels (WooCommerce, Shopify, PrestaShop) of the tenant, module "integrations" (Laravel
/// "EcommerceChannelController"): read for GET, write otherwise. Credentials are never returned.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/ecommerce/channels")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class EcommerceChannelsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The module that guards the endpoints.</summary>
    public const string Module = "integrations";

    private const string Resource = "ecommerce_channel";

    /// <summary>Lists the channels as a grid page.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of channels, or the distinct values of a column.</returns>
    [HttpGet("", Name = "ecommerce.channels.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<EcommerceChannelDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListEcommerceChannelsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var page = result.Page!;
        var rows = new GridPagedResult<EcommerceChannelDto>([.. page.Items.Select(c => c.WithWebhookUrl(Request))], page.Total, page.CurrentPage, page.PerPage);
        var message = await messages.ForResourceAsync("list_retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(rows, message));
    }

    /// <summary>
    /// Creates a channel. The webhook secret is returned once, in this answer only. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>201 with the channel.</returns>
    [HttpPost("", Name = "ecommerce.channels.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EcommerceChannelDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<CreateEcommerceChannelCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EcommercePayload.CreateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var channel = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("created", Resource, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(channel.WithWebhookUrl(Request), message));
    }

    /// <summary>Shows a channel.</summary>
    /// <param name="id">The channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The channel view.</returns>
    [HttpGet("{id:guid}", Name = "ecommerce.channels.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<EcommerceChannelDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var channel = await mediator.Send(new GetEcommerceChannelQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("retrieved", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(channel.WithWebhookUrl(Request), message));
    }

    /// <summary>
    /// Changes a channel; only the fields that are sent change. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The channel.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved channel.</returns>
    [HttpPut("{id:guid}", Name = "ecommerce.channels.update")]
    [HttpPatch("{id:guid}")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<EcommerceChannelDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<UpdateEcommerceChannelCommand> validator, CancellationToken cancellationToken)
    {
        var command = await EcommercePayload.UpdateAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var channel = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.ForResourceAsync("updated", Resource, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(channel.WithWebhookUrl(Request), message));
    }

    /// <summary>Removes a channel with its mappings.</summary>
    /// <param name="id">The channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty answer.</returns>
    [HttpDelete("{id:guid}", Name = "ecommerce.channels.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteEcommerceChannelCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ecommerce.messages.channel_deleted", "The channel was removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Synchronizes the orders, the stock and optionally the products with the shop. Send an "Idempotency-Key" header to make
    /// retries safe.
    /// </summary>
    /// <param name="id">The channel.</param>
    /// <param name="body">The optional body with the "filters" to run.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary of every run.</returns>
    [HttpPost("{id:guid}/sync", Name = "ecommerce.channels.sync")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<IReadOnlyDictionary<string, object>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sync(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<SyncEcommerceChannelCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await EcommercePayload.SyncAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var summary = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("ecommerce.messages.sync_done", "The synchronization completed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(summary, message));
    }

    /// <summary>Checks that the shop answers with the stored credentials.</summary>
    /// <param name="id">The channel.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the shop is reachable.</returns>
    [HttpPost("{id:guid}/test-connection", Name = "ecommerce.channels.test-connection")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ConnectionTestDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TestConnection(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TestEcommerceConnectionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = result.Connected
            ? await messages.TranslateAsync("ecommerce.messages.connection_ok", "The connection works.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("ecommerce.messages.connection_failed", "The shop could not be reached.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
