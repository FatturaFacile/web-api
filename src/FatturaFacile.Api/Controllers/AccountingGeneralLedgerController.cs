// <copyright file="AccountingGeneralLedgerController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.GeneralLedgerBook;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The general ledger of the mobile accounting API (Laravel "Api\V1\Accounting\GeneralLedgerController", module "ledger"). It needs the
/// read level of the module.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/accounting/general-ledger")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AccountingGeneralLedgerController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Lists a page of the lines of the posted journals between "from_date" and "to_date" (both required), with the totals of the
    /// whole listing and the pagination.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines, the totals and the pagination.</returns>
    [HttpGet(Name = "accounting.general-ledger")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<GeneralLedgerPageDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var page = await mediator.Send(AccountingLedgerRequest.ReadPage(Request.Query), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("accounting.messages.ledger_retrieved", "General ledger retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(page, message));
    }

    /// <summary>
    /// Exports the lines of the posted journals of a period as a CSV file, or, with "format=json", as JSON.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file or the listing.</returns>
    [HttpGet("export", Name = "accounting.general-ledger.export")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Export(CancellationToken cancellationToken)
    {
        var outcome = await mediator.Send(AccountingLedgerRequest.ReadExport(Request.Query), cancellationToken).ConfigureAwait(false);
        if (outcome.File is { } file)
        {
            Response.Headers.CacheControl = "no-store, max-age=0";
            return File(file.Content.ToArray(), file.ContentType, file.FileName);
        }

        var message = await messages.TranslateAsync("accounting.messages.ledger_retrieved", "General ledger retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(outcome.Data, message));
    }
}
