// <copyright file="OpenApiInvoiceConfigurationsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.OpenApiInvoice;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The companies registered at OpenAPI.com.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(OaiRoutes.Root + "/configurations")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class OpenApiInvoiceConfigurationsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the configurations.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    [HttpGet(Name = "openapi-invoice.configurations.index")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OaiConfigurationDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var query = new QueryReader(Request.Query);
        var result = await mediator.Send(new ListOaiConfigurationsQuery(GridRequestReader.Read(Request.Query), query.ReadText("country")), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("openapi_invoice.messages.listed", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Mirrors the remote configurations.</summary>
    /// <param name="body">The optional country.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome.</returns>
    [HttpPost("sync", Name = "openapi-invoice.configurations.sync")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiSyncResultDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Sync([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OaiCountryBody? body, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SyncOaiConfigurationsCommand(body?.Country), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.synced", "Synchronised.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Registers a company, binding the callbacks unless "bind_callbacks" is false.</summary>
    /// <param name="body">The registration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration.</returns>
    [HttpPost(Name = "openapi-invoice.configurations.store")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiConfigurationDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var command = new CreateOaiConfigurationCommand(OaiRoutes.Body(body), OaiRoutes.RequestAddress(Request));
        var configuration = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.configuration_created", "Company registered.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(configuration, message));
    }

    /// <summary>Shows a configuration.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration.</returns>
    [HttpGet("{id:guid}", Name = "openapi-invoice.configurations.show")]
    [ModuleAccess(OaiRoutes.Module)]
    [ProducesResponseType<ApiResponse<OaiConfigurationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var configuration = await mediator.Send(new GetOaiConfigurationQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.loaded", "Loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(configuration, message));
    }

    /// <summary>Reads a configuration again from the service.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration.</returns>
    [HttpPost("{id:guid}/refresh", Name = "openapi-invoice.configurations.refresh")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiConfigurationDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Refresh(Guid id, CancellationToken cancellationToken)
    {
        var configuration = await mediator.Send(new RefreshOaiConfigurationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.refreshed", "Refreshed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(configuration, message));
    }

    /// <summary>Changes a configuration.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The changes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration.</returns>
    [HttpPatch("{id:guid}", Name = "openapi-invoice.configurations.update")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiConfigurationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, CancellationToken cancellationToken)
    {
        var configuration = await mediator.Send(new UpdateOaiConfigurationCommand(id, OaiRoutes.Body(body)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.saved", "Saved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(configuration, message));
    }

    /// <summary>Deletes a configuration.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An empty success.</returns>
    [HttpDelete("{id:guid}", Name = "openapi-invoice.configurations.destroy")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteOaiConfigurationCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.configuration_deleted", "Company removed.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Binds the event callbacks to the webhook of the company.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="body">The optional events.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The configuration.</returns>
    [HttpPost("{id:guid}/callbacks", Name = "openapi-invoice.configurations.callbacks")]
    [ModuleAccess(OaiRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OaiConfigurationDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Callbacks(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OaiEventsBody? body, CancellationToken cancellationToken)
    {
        var configuration = await mediator.Send(new RegisterOaiCallbacksCommand(id, body?.Events, OaiRoutes.RequestAddress(Request)), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("openapi_invoice.messages.callbacks_registered", "Callbacks registered.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(configuration, message));
    }
}
