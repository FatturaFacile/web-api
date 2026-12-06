// <copyright file="LedgerPayrollPostingsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Payroll;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The payroll runs and their state towards the ledger (Laravel "PayrollLedgerController", module "ledger"). The accounting roles of
/// the tenant are checked by the handlers. Send an "Idempotency-Key" header to make retries safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route + "/payroll-postings")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerPayrollPostingsController(ISender mediator) : ControllerBase
{
    /// <summary>
    /// Lists the payroll runs, latest run date first ("status" filter).
    /// </summary>
    /// <param name="status">The status filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The postings.</returns>
    [HttpGet(Name = "general-ledger.payroll-postings.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<PayrollLedgerPostingDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index([FromQuery(Name = "status")] string? status, CancellationToken cancellationToken)
    {
        var postings = await mediator.Send(new ListPayrollPostingsQuery(string.IsNullOrWhiteSpace(status) ? null : status.Trim()), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(postings));
    }

    /// <summary>
    /// Posts a payroll run that was waiting, or books the reversal of a reopened one.
    /// </summary>
    /// <param name="runId">The payroll run identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The posting.</returns>
    [HttpPost("{runId:guid}/post", Name = "general-ledger.payroll-postings.post")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayrollLedgerPostingDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Post(Guid runId, CancellationToken cancellationToken)
    {
        var posting = await mediator.Send(new PostPayrollRunCommand(runId), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(posting));
    }
}
