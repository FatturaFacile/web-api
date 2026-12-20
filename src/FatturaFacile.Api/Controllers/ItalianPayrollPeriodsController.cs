// <copyright file="ItalianPayrollPeriodsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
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
using Microsoft.AspNetCore.Mvc.ModelBinding;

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

    /// <summary>
    /// Checks the attendance of the month (employees without a tax code and time entries that were never closed are errors) and, when there are
    /// no errors, marks the month as validated. The report is answered and kept on the period; the body may carry the fringe benefits.
    /// </summary>
    /// <param name="id">The period.</param>
    /// <param name="body">The request body: fringe_benefits, a list of employee_id and amount (it may be empty).</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/validate", Name = "italian-payroll.periods.validate")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<AttendanceValidationReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ValidateAttendance(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<ValidateItalianPayrollAttendanceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianPayrollPayload.ValidateAttendanceAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Exports the validated attendance to the payroll consultant as a CSV file (causal codes of the saved mappings) and moves the month to
    /// "exported_to_cdl". Send an "Idempotency-Key" header to make the retries of the write safe.
    /// </summary>
    /// <param name="id">The period.</param>
    /// <param name="body">The request body: consultant_format and company_code.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpPost("{id:guid}/export", Name = "italian-payroll.periods.export")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Produces("text/csv", "application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExportAttendance(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<ExportItalianPayrollAttendanceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianPayrollPayload.ExportAttendanceAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var file = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>
    /// Imports the PDF bundle of the payslips the consultant returned: each employee is found by tax code or employee number and gets the
    /// pages in a payslip kept in the encrypted vault, which the employee then reaches through "my-payslips". Send an "Idempotency-Key" header
    /// to make the retries of the write safe.
    /// </summary>
    /// <param name="id">The period.</param>
    /// <param name="upload">The PDF bundle (form field "bundle_pdf", up to 50 MB).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/cedolini", Name = "italian-payroll.periods.cedolini")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<CedoliniImportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> ImportCedolini(Guid id, [FromForm(Name = "bundle_pdf")] IFormFile? upload, CancellationToken cancellationToken)
    {
        var command = await ItalianPayrollPayload.CedoliniAsync(id, upload, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(await mediator.Send(command, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists who opened the payslips of the month, the latest first; "employee_id" narrows the list to one employee.</summary>
    /// <param name="id">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/download-audit", Name = "italian-payroll.periods.audit")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ItalianPayrollDownloadAuditDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> DownloadAudit(Guid id, CancellationToken cancellationToken)
    {
        var employeeId = new QueryReader(Request.Query).ReadGuid("employee_id");
        return await LoadedAsync(await mediator.Send(new GetItalianPayrollDownloadAuditQuery(id, employeeId), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Summarizes the taxes and contributions of the month to pay with the F24 form (needs the accounting figures of the month).</summary>
    /// <param name="id">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/f24", Name = "italian-payroll.periods.f24")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ItalianPayrollF24SummaryDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> F24(Guid id, CancellationToken cancellationToken) =>
        await LoadedAsync(await mediator.Send(new GetItalianPayrollF24Query(id), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Marks the salaries of the month as paid (the payslips must be imported and the accounting figures recorded). A month that is already
    /// paid is answered as it is. Send an "Idempotency-Key" header to make the retries of the write safe.
    /// </summary>
    /// <param name="id">The period.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/mark-paid", Name = "italian-payroll.periods.paid")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ItalianPayrollPeriodDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MarkPaid(Guid id, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new MarkItalianPayrollPeriodPaidCommand(id), cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);

    /// <summary>Writes the SEPA credit transfer file (pain.001) that pays the net salaries of the month; nothing is stored.</summary>
    /// <param name="id">The period.</param>
    /// <param name="body">The request body: debtor_name, debtor_iban, debtor_bic and execution_date.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The XML file.</returns>
    [HttpPost("{id:guid}/sepa", Name = "italian-payroll.periods.sepa")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Produces("application/xml", "application/json")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Sepa(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<GenerateItalianPayrollSepaCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ItalianPayrollPayload.SepaAsync(id, body, validator, cancellationToken).ConfigureAwait(false);
        var file = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
