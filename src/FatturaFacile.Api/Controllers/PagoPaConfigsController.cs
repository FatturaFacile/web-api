// <copyright file="PagoPaConfigsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PagoPa;
using FatturaFacile.Api.PagoPaEbillHub;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The PagoPA configurations of the creditors (Laravel "PagoPaConfigController", module "pagopa_ebill").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal/pagopa/configs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PagoPaConfigsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = EbillHubBillersController.Module;

    /// <summary>Lists the PagoPA configurations, newest first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "pagopa.configs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PagoPaConfigDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPagoPaConfigsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "pagopa.message.configs_listed", "PagoPA configurations retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Creates a PagoPA configuration: creditor_fiscal_code, creditor_name, station_id, intermediary_id and aux_digit are required, and
    /// the aux digit 3 needs a segregation_code; the secrets (api_key, the mTLS certificate and key, app_io_api_key, webhook_secret) are
    /// stored protected and never returned.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("", Name = "pagopa.configs.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PagoPaConfigDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SavePagoPaConfigCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PagoPaPayload.ConfigAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.config_created", "PagoPA configuration created.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows a PagoPA configuration.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "pagopa.configs.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PagoPaConfigDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPagoPaConfigQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.config_loaded", "PagoPA configuration retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Changes a PagoPA configuration; a field that is not sent keeps its value, and a secret sent as null is erased.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "pagopa.configs.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PagoPaConfigDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SavePagoPaConfigCommand> validator, CancellationToken cancellationToken)
    {
        var command = await PagoPaPayload.ConfigAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.config_updated", "PagoPA configuration updated.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a PagoPA configuration; its debt positions keep their history.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{id:guid}", Name = "pagopa.configs.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeletePagoPaConfigCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.config_deleted", "PagoPA configuration deleted.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>Asks the PagoPA services whether they answer and accept the credentials of a configuration; nothing is stored.</summary>
    /// <param name="id">The configuration.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/test-connection", Name = "pagopa.configs.test-connection")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PagoPaConnectionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> TestConnection(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new TestPagoPaConfigConnectionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("pagopa.message.connection_tested", "Connection tested.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
