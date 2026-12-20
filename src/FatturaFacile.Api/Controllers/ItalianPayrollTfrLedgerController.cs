// <copyright file="ItalianPayrollTfrLedgerController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ItalianPayroll;
using FatturaFacile.Application.Responses;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The severance pay (TFR) accrued by the Italian payroll. Reading needs the "italian_payroll" module.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/italian-payroll/tfr-ledger")]
[Produces("application/json")]
public sealed class ItalianPayrollTfrLedgerController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "italian_payroll";

    /// <summary>Reads the TFR accrued month by month in a year; "foi_percent" (the yearly FOI increase) adds the estimated revaluation.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "italian-payroll.tfr-ledger")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ItalianTfrLedgerDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var reader = new QueryReader(Request.Query);
        var query = new GetItalianTfrLedgerQuery(reader.ReadInt("year"), reader.ReadGuid("legal_entity_id"), reader.ReadDecimal("foi_percent"));
        return await LoadedAsync(await mediator.Send(query, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }
}
