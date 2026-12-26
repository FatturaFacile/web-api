// <copyright file="IntegrationsApiKeysController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Idempotency;
using FatturaFacile.Api.Integrations;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Api.TransferPricing;
using FatturaFacile.Application.Integrations;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The API keys of the tenant.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(IntegrationsRoutes.Root)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class IntegrationsApiKeysController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The scopes and the request limits.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The scopes.</returns>
    [HttpGet("api-key-scopes", Name = "integrations.api-keys.scopes")]
    [ModuleAccess(IntegrationsRoutes.Module)]
    [ProducesResponseType<ApiResponse<ApiKeyScopesDto>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Scopes(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetApiKeyScopesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.scopes_loaded", "API key scopes loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>The keys, without their secrets.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of keys, or the values of a column.</returns>
    [HttpGet("api-keys", Name = "integrations.api-keys.index")]
    [ModuleAccess(IntegrationsRoutes.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ApiKeyDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListApiKeysQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("integrations.messages.keys_listed", "API keys loaded.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates a key; the token is returned only here.</summary>
    /// <param name="command">The key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The key with its token.</returns>
    [HttpPost("api-keys", Name = "integrations.api-keys.store")]
    [ModuleAccess(IntegrationsRoutes.Module, ModuleAccessLevel.Write)]
    [RedactStoredResponse("token")]
    [ProducesResponseType<ApiResponse<IssuedApiKeyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Store([FromBody] CreateApiKeyCommand command, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.key_created", "API key created.", cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store";
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Revokes a key and creates its replacement.</summary>
    /// <param name="id">The key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new key with its token.</returns>
    [HttpPost("api-keys/{id:guid}/rotate", Name = "integrations.api-keys.rotate")]
    [ModuleAccess(IntegrationsRoutes.Module, ModuleAccessLevel.Write)]
    [RedactStoredResponse("token")]
    [ProducesResponseType<ApiResponse<IssuedApiKeyDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Rotate(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RotateApiKeyCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.key_rotated", "API key rotated.", cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store";
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Revokes a key at once.</summary>
    /// <param name="id">The key.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The revoked key.</returns>
    [HttpDelete("api-keys/{id:guid}", Name = "integrations.api-keys.revoke")]
    [ModuleAccess(IntegrationsRoutes.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ApiKeyDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [SuppressMessage(TransferPricingRoutes.CsrfCategory, TransferPricingRoutes.CsrfRule, Justification = TransferPricingRoutes.CsrfJustification)]
    public async Task<IActionResult> Revoke(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RevokeApiKeyCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("integrations.messages.key_revoked", "API key revoked.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
