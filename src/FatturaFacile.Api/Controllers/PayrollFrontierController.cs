// <copyright file="PayrollFrontierController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.PayrollManagement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger.Export;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Cross-border (IT-CH) frontier workers of the payroll module: the fiscal profile and its eligibility check, the border
/// municipalities, the teleworking threshold, the payslip breakdown, the Art. 165 TUIR statement and the salary certificate,
/// attendance attestation and municipal compensation documents. Reading and exporting needs "payroll.read" and changing needs
/// "payroll.write" (owners and administrators have both). Send an "Idempotency-Key" header to make the retries of a write safe.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class PayrollFrontierController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "payroll";
    private const string ListedKey = "payroll.message.listed";
    private const string ListedText = "Payroll data loaded.";
    private const string SavedKey = "payroll.message.saved";
    private const string SavedText = "Saved.";

    /// <summary>Gets the frontier fiscal profile of an employee with the automatic eligibility check: suggested and effective regime and the anomalies as codes.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("employees/{employeeId:guid}/frontier-profile", Name = "payroll.frontier.profile.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FrontierProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ShowProfile(Guid employeeId, [FromServices] IValidator<GetFrontierProfileQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.FilteredAsync(Request.Query, filter => new GetFrontierProfileQuery(employeeId, filter), validator, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(query, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Saves the regime, the dates of the status, the municipality of residence in the 20 km zone, the daily return and the Swiss permit of a frontier worker.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("employees/{employeeId:guid}/frontier-profile", Name = "payroll.frontier.profile.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FrontierProfileDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveProfile(Guid employeeId, [FromBody] JsonElement body, [FromServices] IValidator<SaveFrontierProfileCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FrontierPayload.ProfileAsync(employeeId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(SavedKey, SavedText, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the municipalities of the 20 km border zone: the shared list and the ones of the company (search narrows by name or ISTAT code).</summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("frontier-workers/border-municipalities", Name = "payroll.frontier.municipalities.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<FrontierMunicipalityDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Municipalities([FromServices] IValidator<ListFrontierMunicipalitiesQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.FilteredAsync(Request.Query, filter => new ListFrontierMunicipalitiesQuery(filter), validator, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(query, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Adds or updates a municipality of the company in the border zone list.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("frontier-workers/border-municipalities", Name = "payroll.frontier.municipalities.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FrontierMunicipalityDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveMunicipality([FromBody] JsonElement body, [FromServices] IValidator<SaveFrontierMunicipalityCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FrontierPayload.MunicipalityAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(SavedKey, SavedText, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Gets the data of the cantonal financial compensation: workers, days worked in Switzerland, gross pay and withholding tax by municipality of residence (regime: old by default, new or all).</summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("frontier-workers/municipal-compensation", Name = "payroll.frontier.municipal-compensation.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FrontierCompensationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MunicipalCompensation([FromServices] IValidator<GetMunicipalCompensationQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.FilteredAsync(Request.Query, filter => new GetMunicipalCompensationQuery(filter), validator, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(query, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Exports the cantonal financial compensation data by municipality as a CSV file. The layout belongs to this application and is not an official file; the note travels in the "X-Filing-Summary" header.</summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The CSV file.</returns>
    [HttpGet("frontier-workers/municipal-compensation-export", Name = "payroll.frontier.municipal-compensation.export")]
    [ModuleAccess(Module)]
    [Produces("text/csv")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExportMunicipalCompensation([FromServices] IValidator<ExportMunicipalCompensationQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.FilteredAsync(Request.Query, filter => new ExportMunicipalCompensationQuery(filter), validator, cancellationToken).ConfigureAwait(false);
        var file = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        Response.Headers["X-Filing-Summary"] = Uri.EscapeDataString(file.Summary);
        return File(file.Content.ToArray(), "text/csv; charset=UTF-8", file.FileName);
    }

    /// <summary>Simulates the Art. 165 TUIR credit from the figures given; nothing is read or saved.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("frontier-workers/tax-simulations/art165", Name = "payroll.frontier.tax-simulations.art165")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FrontierStatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Simulate([FromBody] JsonElement body, [FromServices] IValidator<SimulateArt165Query> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.SimulationAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(query, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the HR dashboard of the 25 % teleworking threshold: key figures and, per frontier worker, the remote days, the remaining budget and the level.</summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("frontier-workers/telework-dashboard", Name = "payroll.frontier.telework.dashboard")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FrontierDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dashboard([FromServices] IValidator<GetTeleworkDashboardQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.FilteredAsync(Request.Query, filter => new GetTeleworkDashboardQuery(filter), validator, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(query, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the days in Switzerland, the remote days in Italy and the compliance with the daily return of a worker in a year.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("frontier-workers/{employeeId:guid}/attendance-attestation", Name = "payroll.frontier.attestation.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FrontierAttestationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Attestation(Guid employeeId, [FromServices] IValidator<GetAttendanceAttestationQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.FilteredAsync(Request.Query, filter => new GetAttendanceAttestationQuery(employeeId, filter), validator, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(query, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads the PDF of the attendance and border return attestation, in the language of the user.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("frontier-workers/{employeeId:guid}/attendance-attestation/pdf", Name = "payroll.frontier.attestation.pdf")]
    [ModuleAccess(Module)]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AttestationPdf(Guid employeeId, [FromServices] IValidator<GetAttendanceAttestationPdfQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.FilteredAsync(Request.Query, filter => new GetAttendanceAttestationPdfQuery(employeeId, filter), validator, cancellationToken).ConfigureAwait(false);
        return Download(await mediator.Send(query, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Gets the Swiss gross, the social deductions, the theoretical 100 % withholding tax against the one withheld, the net pay and the euro conversion of a payslip (exchange_rate optional).</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="payslipId">The payslip.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("frontier-workers/{employeeId:guid}/payslips/{payslipId:guid}/cross-border-breakdown", Name = "payroll.frontier.payslips.breakdown")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FrontierBreakdownDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Breakdown(Guid employeeId, Guid payslipId, [FromServices] IValidator<GetPayslipBreakdownQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.StatementAsync(Request, options => new GetPayslipBreakdownQuery(employeeId, payslipId, options), validator, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(query, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Gets the data of the Swiss salary certificate with the box 15 annotations on the frontier regime, the teleworking days in Italy and the municipality of residence.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("frontier-workers/{employeeId:guid}/salary-certificate", Name = "payroll.frontier.certificate.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FrontierCertificateDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Certificate(Guid employeeId, [FromServices] IValidator<GetSalaryCertificateQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.FilteredAsync(Request.Query, filter => new GetSalaryCertificateQuery(employeeId, filter), validator, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(query, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Downloads the PDF of the salary certificate with the box 15 annotations, in the language of the user.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("frontier-workers/{employeeId:guid}/salary-certificate/pdf", Name = "payroll.frontier.certificate.pdf")]
    [ModuleAccess(Module)]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CertificatePdf(Guid employeeId, [FromServices] IValidator<GetSalaryCertificatePdfQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.FilteredAsync(Request.Query, filter => new GetSalaryCertificatePdfQuery(employeeId, filter), validator, cancellationToken).ConfigureAwait(false);
        return Download(await mediator.Send(query, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Gets the annual Art. 165 TUIR statement of a new frontier worker from the closed runs: income, franchigia, IRPEF, Swiss tax paid and the foreign tax credit.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("frontier-workers/{employeeId:guid}/tax-statement-art165", Name = "payroll.frontier.statement.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FrontierStatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Statement(Guid employeeId, [FromServices] IValidator<GetArt165StatementQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.StatementAsync(Request, options => new GetArt165StatementQuery(employeeId, options), validator, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(query, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Freezes the Art. 165 TUIR statement of the year with the exchange rate it was calculated with; a second call replaces the first.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("frontier-workers/{employeeId:guid}/tax-statement-art165", Name = "payroll.frontier.statement.freeze")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FrontierStatementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Freeze(Guid employeeId, [FromServices] IValidator<FreezeArt165StatementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FrontierPayload.StatementAsync(Request, options => new FreezeArt165StatementCommand(employeeId, options), validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(SavedKey, SavedText, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Downloads the PDF of the annual Art. 165 TUIR statement, in the language of the user.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF.</returns>
    [HttpGet("frontier-workers/{employeeId:guid}/tax-statement-art165/pdf", Name = "payroll.frontier.statement.pdf")]
    [ModuleAccess(Module)]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StatementPdf(Guid employeeId, [FromServices] IValidator<GetArt165StatementPdfQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.StatementAsync(Request, options => new GetArt165StatementPdfQuery(employeeId, options), validator, cancellationToken).ConfigureAwait(false);
        return Download(await mediator.Send(query, cancellationToken).ConfigureAwait(false));
    }

    /// <summary>Gets the days a worker logged in a year (Switzerland, remote from Italy, trips, leave) with the teleworking position they lead to.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("frontier-workers/{employeeId:guid}/telework-logs", Name = "payroll.frontier.telework.logs.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FrontierTeleworkLogsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Logs(Guid employeeId, [FromServices] IValidator<GetTeleworkLogsQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.FilteredAsync(Request.Query, filter => new GetTeleworkLogsQuery(employeeId, filter), validator, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(query, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Saves the days a worker worked in Switzerland, in Italy or elsewhere: a day that is logged is replaced, the other days stay.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("frontier-workers/{employeeId:guid}/telework-logs", Name = "payroll.frontier.telework.logs.save")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FrontierTeleworkLogsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveLogs(Guid employeeId, [FromBody] JsonElement body, [FromServices] IValidator<SaveTeleworkLogsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FrontierPayload.TeleworkLogsAsync(employeeId, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Imports the days a worker clocked in, and the remote days of the human resources module, into the work location ledger of a year; the days typed in by a user are kept.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("frontier-workers/{employeeId:guid}/telework-logs/import-attendance", Name = "payroll.frontier.telework.logs.import-attendance")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FrontierImportResultDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ImportAttendance(Guid employeeId, [FromServices] IValidator<ImportTeleworkAttendanceCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FrontierPayload.YearAsync(Request, filter => new ImportTeleworkAttendanceCommand(employeeId, filter), validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Records a notice to a worker whose teleworking ratio reached the warning level of the year; a worker below it gets none ("sent" is false). The delivery channels are not part of the module yet.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("frontier-workers/{employeeId:guid}/telework-notices", Name = "payroll.frontier.telework.notices.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<FrontierNoticeDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SendNotice(Guid employeeId, [FromBody] JsonElement body, [FromServices] IValidator<SendTeleworkNoticeCommand> validator, CancellationToken cancellationToken)
    {
        var command = await FrontierPayload.NoticeAsync(employeeId, body, validator, cancellationToken).ConfigureAwait(false);
        return await SavedAsync(command, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Checks a planned period of teleworking from Italy against the 25 % threshold of the year; nothing is saved.</summary>
    /// <param name="employeeId">The employee.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("frontier-workers/{employeeId:guid}/telework-requests/validate", Name = "payroll.frontier.telework.requests.validate")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<FrontierTeleworkRequestCheckDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ValidateRequest(Guid employeeId, [FromBody] JsonElement body, [FromServices] IValidator<ValidateTeleworkRequestQuery> validator, CancellationToken cancellationToken)
    {
        var query = await FrontierPayload.TeleworkRequestAsync(employeeId, body, validator, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(query, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IActionResult> SavedAsync<TResult>(IRequest<TResult> request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(SavedKey, SavedText, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> ListedAsync<TResult>(IRequest<TResult> request, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(request, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(ListedKey, ListedText, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private FileContentResult Download(LedgerExportFile file) => File(file.Content.ToArray(), file.ContentType, file.FileName);
}
