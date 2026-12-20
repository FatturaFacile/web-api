// <copyright file="ItalianPayrollPeriodsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.ItalianPayroll;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ItalianPayroll;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The months of Italian payroll. Reading needs the "italian_payroll" module and changing needs write access to it.
/// Send an "Idempotency-Key" header to make the retries of a write safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/italian-payroll/periods")]
[Produces("application/json")]
public sealed class ItalianPayrollPeriodsController(ISender mediator, ResourceMessages messages) : PayrollResponseController(messages)
{
    private const string Module = "italian_payroll";

    /// <summary>Lists the periods, the newest month first (the grid parameters sort, filter and page the list).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "italian-payroll.periods.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItalianPayrollPeriodDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken) =>
        await ListedAsync(await mediator.Send(new ListItalianPayrollPeriodsQuery(GridRequestReader.Read(Request.Query)), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Opens the payroll of a month; when the month is already open its period is answered with status 200 instead of 201.</summary>
    /// <param name="body">The request body: year, month, legal_entity_id and whether the thirteenth and fourteenth month salaries are included.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "italian-payroll.periods.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianPayrollPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType<ApiResponse<ItalianPayrollPeriodDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<StoreItalianPayrollPeriodCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianPayrollPayload.PeriodAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var saved = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return saved.Created
            ? await CreatedAsync(saved.Period, cancellationToken).ConfigureAwait(false)
            : await SavedAsync(saved.Period, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Reads a period.</summary>
    /// <param name="id">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "italian-payroll.periods.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ItalianPayrollPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetItalianPayrollPeriodQuery(id), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Records the accounting figures the consultant calculated for the month and posts them to the general ledger on the last day of the month
    /// (the gross wages must equal the net payable plus the employee INPS, the IRPEF and the surtaxes, and every role with an amount needs its ledger account).
    /// </summary>
    /// <param name="id">The period.</param>
    /// <param name="body">The request body: the amounts of the consultant and, optionally, the net salary of each employee.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/accounting-import", Name = "italian-payroll.periods.accounting")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AccountingImportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ImportAccounting(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ImportAccountingCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianPayrollPayload.AccountingAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }
}
