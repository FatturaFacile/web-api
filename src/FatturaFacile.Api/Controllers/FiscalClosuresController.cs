// <copyright file="FiscalClosuresController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The ledger of the daily Z closures.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/fiscal-printers/closures")]
[Produces("application/json")]
[Authorize]
[RequireTenantContext]
[ModuleAccess(FiscalPrintersModule.Name)]
public sealed class FiscalClosuresController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>Lists the closures, newest first, with the figures of the selection in "meta.kpis".</summary>
    /// <param name="fiscalDeviceId">The device.</param>
    /// <param name="transmissionStatus">The state.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet(Name = "fiscal-printers.closures.index")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FiscalClosureDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The bound query of the list.")]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "fiscal_device_id")] Guid? fiscalDeviceId,
        [FromQuery(Name = "transmission_status")] string? transmissionStatus,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListFiscalClosuresQuery(fiscalDeviceId, transmissionStatus, from, to, page, perPage), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.listed", "Records retrieved.", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(result.Page.ToMeta(), StringComparer.Ordinal) { ["kpis"] = result.Kpis };
        return Ok(ApiResponse.Success(result.Page.Items, message, meta));
    }

    /// <summary>Shows a closure.</summary>
    /// <param name="id">The closure.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpGet("{id:guid}", Name = "fiscal-printers.closures.show")]
    [ProducesResponseType<ApiResponse<FiscalClosureDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetFiscalClosureQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.closure_shown", "Daily closure retrieved.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the Z report XML of a closure.</summary>
    /// <param name="id">The closure.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/xml", Name = "fiscal-printers.closures.xml")]
    [Produces("application/xml", "application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Xml(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetFiscalClosureXmlQuery(id), cancellationToken).ConfigureAwait(false);
        return File(Encoding.UTF8.GetBytes(file.Content), "application/xml; charset=utf-8", file.FileName);
    }

    /// <summary>Sends a pending or rejected Italian closure to the tax authority again.</summary>
    /// <param name="id">The closure.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    [HttpPost("{id:guid}/retry-transmission", Name = "fiscal-printers.closures.retry")]
    [ModuleAccess(FiscalPrintersModule.Name, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FiscalClosureDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Retry(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RetryFiscalClosureTransmissionCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("fiscal_printers.closure_retried", "Closure transmission retried.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }
}
