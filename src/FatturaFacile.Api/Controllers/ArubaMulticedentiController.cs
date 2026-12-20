// <copyright file="ArubaMulticedentiController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.ArubaEInvoicing;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The companies managed through the Aruba account (module "system").</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/settings/aruba/multicedenti")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ArubaMulticedentiController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "system";

    /// <summary>Lists the companies of the account.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("", Name = "aruba.multicedenti.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ArubaMulticedenteDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListArubaMulticedentiQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false);
        return await result.ToResponseAsync(messages, "aruba.message.multicedenti_listed", "Aruba companies retrieved.", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Asks Aruba for the usage report of the companies. A report that is not ready is a 202: ask again later.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("report", Name = "aruba.multicedenti.report")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ArubaMulticedentiReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<ArubaMulticedentiReportDto>>(StatusCodes.Status202Accepted)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Report(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ReportArubaMulticedentiCommand(), cancellationToken).ConfigureAwait(false);
        var message = result.Ready
            ? await messages.TranslateAsync("aruba.message.report_ready", "Aruba usage report ready.", cancellationToken).ConfigureAwait(false)
            : await messages.TranslateAsync("aruba.message.report_pending", "Aruba is still preparing the usage report. Try again later.", cancellationToken).ConfigureAwait(false);
        return StatusCode(result.Ready ? StatusCodes.Status200OK : StatusCodes.Status202Accepted, ApiResponse.Success(result, message));
    }

    /// <summary>Reads the companies of the account from Aruba.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("sync", Name = "aruba.multicedenti.sync")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ArubaMulticedentiSyncDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sync(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SyncArubaMulticedentiCommand(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.multicedenti_synced", "Aruba companies synchronized.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Shows a company of the account, aligned with Aruba first.</summary>
    /// <param name="id">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "aruba.multicedenti.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ArubaMulticedenteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetArubaMulticedenteQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("aruba.message.multicedente_loaded", "Aruba company retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
