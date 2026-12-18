// <copyright file="HumanResourcesTimeBankController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.HumanResources;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.HumanResources.Hcm;
using FatturaFacile.Application.HumanResources.Onboarding;
using FatturaFacile.Application.HumanResources.Reconciliation;
using FatturaFacile.Application.HumanResources.Shifts;
using FatturaFacile.Application.HumanResources.TimeBank;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The time bank (banca ore), the monthly payroll reconciliation with its lock and exports, the dashboard of the human capital,
/// the own shifts and the onboarding checklists. Everybody reads their own time bank and the managers of the working time
/// (owners and administrators) read and change those of the others; the other routes need access to the human resources module.
/// Writes into a closed month answer 409.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/hr")]
[Produces("application/json")]
[RequireTenantContext]
[Authorize]
public sealed class HumanResourcesTimeBankController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "hr";
    private const int LedgerPerPage = 200;
    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Reads the balance of a time bank: the balance in minutes at today minus the expired credits, the credits about to expire and
    /// the cap and expiry rules. Query: "employee_id" (a user; the signed-in user by default).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("time-bank/balance", Name = "hr.time-bank.balance")]
    [ProducesResponseType<ApiResponse<TimeBankBalanceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Balance(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTimeBankBalanceQuery(QueryGuid("employee_id")), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_bank_balance", "Time bank balance", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the append-only lines of a time bank ledger, newest first. Query: "employee_id", "from", "to".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("time-bank/ledger", Name = "hr.time-bank.ledger")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<TimeBankEntryDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Ledger(CancellationToken cancellationToken)
    {
        var query = new ListTimeBankLedgerQuery(GridRequestReader.Read(Request.Query, LedgerPerPage), QueryGuid("employee_id"), QueryDate("from"), QueryDate("to"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.time_bank_ledger", "Time bank ledger", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Corrects a time bank by hand, with signed minutes and a mandatory reason. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("time-bank/adjustments", Name = "hr.time-bank.adjust")]
    [ProducesResponseType<ApiResponse<TimeBankEntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Adjust([FromBody] JsonElement body, [FromServices] IValidator<AdjustTimeBankCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeBankPayload.AdjustAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.time_bank_adjusted", "Time bank adjusted", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Enters the opening balance of a time bank, once per employee. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("time-bank/opening-balance", Name = "hr.time-bank.opening")]
    [ProducesResponseType<ApiResponse<TimeBankEntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Opening([FromBody] JsonElement body, [FromServices] IValidator<OpenTimeBankCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeBankPayload.OpenAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.time_bank_opened", "Opening balance entered", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Converts the overtime of a month into time off credit. Only the overtime rules flagged "time_bank_eligible" are converted,
    /// with their credit percent; the cap of the employee limits the credit. It is idempotent per month and rule.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("time-bank/conversions", Name = "hr.time-bank.convert")]
    [ProducesResponseType<ApiResponse<TimeBankConversionDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConvertOvertime([FromBody] JsonElement body, [FromServices] IValidator<ConvertOvertimeToTimeBankCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeBankPayload.ConvertAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_bank_converted", "Overtime converted", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Takes time off from the time bank; refused when the balance does not cover it. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("time-bank/time-off", Name = "hr.time-bank.time-off")]
    [ProducesResponseType<ApiResponse<TimeBankEntryDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> TimeOff([FromBody] JsonElement body, [FromServices] IValidator<TakeTimeBankTimeOffCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeBankPayload.TimeOffAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.time_bank_time_off", "Time off booked", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Sets the cap and the credit lifetime of the time bank of an employee; a null limit removes it.</summary>
    /// <param name="employeeId">The employee (a user).</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("time-bank/settings/{employeeId:guid}", Name = "hr.time-bank.settings")]
    [ProducesResponseType<ApiResponse<TimeBankBalanceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Settings(Guid employeeId, [FromBody] JsonElement body, [FromServices] IValidator<SaveTimeBankSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeBankPayload.SettingsAsync(employeeId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.time_bank_settings", "Time bank settings saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Checks a payroll month: the anomalies per employee (missing clock out, scheduled days without a record, leave still pending,
    /// overtime above the limits, rest and weekly limit violations, overlapping leave) and the payable hours per employee and in
    /// total. The anomalies are paged and can be filtered by "severity", "code" and "employee_id".
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("payroll-reconciliation/{year:int}/{month:int}", Name = "hr.payroll-reconciliation.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<PayrollReconciliationDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reconciliation(int year, int month, CancellationToken cancellationToken)
    {
        var query = new GetPayrollReconciliationQuery(year, month, QueryText("severity"), QueryText("code"), QueryGuid("employee_id"), QueryInt("page"), QueryInt("per_page"));
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("hr.message.payroll_reconciliation", "Reconciliation checked", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["anomalies"] = new { current_page = result.Page.CurrentPage, per_page = result.Page.PerPage, total = result.Page.Total, last_page = result.Page.LastPage },
        };
        return Ok(ApiResponse.Success(result.Reconciliation, message, meta));
    }

    /// <summary>
    /// Locks a payroll month: the working time is closed and the reconciliation is kept as a snapshot. Blocking anomalies refuse the
    /// lock (422) unless "acknowledge_blocking_anomalies" is true and "override_reason" states why. A month that is already locked
    /// answers 409.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="body">The request body, which may be empty.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("payroll-reconciliation/{year:int}/{month:int}/lock", Name = "hr.payroll-reconciliation.lock")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<PayrollReconciliationLockDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> LockMonth(int year, int month, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body, [FromServices] IValidator<LockPayrollReconciliationCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeBankPayload.LockAsync(year, month, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.payroll_reconciliation_locked", "Month locked", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Exports a locked payroll month from its snapshot: "lul_csv", "lul_json", "lul_xml" (Libro Unico del Lavoro, Italian employees
    /// by default) or "swissdec_elm" (ELM-ready salary declaration structure, Swiss employees by default; not validated against the
    /// official schema and not Swissdec certified). "jurisdiction" is CH, IT or all. A month that is not locked answers 409.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("payroll-reconciliation/{year:int}/{month:int}/export", Name = "hr.payroll-reconciliation.export")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ExportMonth(int year, int month, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportPayrollReconciliationQuery(year, month, QueryText("format"), QueryText("jurisdiction")), cancellationToken).ConfigureAwait(false);
        Response.Headers["X-Swissdec-Certified"] = "false";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>
    /// Builds the dashboard of the human capital: the headcount, what expires within "days" (60 by default), the leave requests that
    /// wait for approval and the readiness of the payroll month ("year" and "month", the previous month by default).
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("hcm-dashboard", Name = "hr.hcm-dashboard.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<HcmDashboardDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Dashboard(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetHcmDashboardQuery(QueryInt("days"), QueryInt("year"), QueryInt("month")), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.hcm_dashboard", "HCM dashboard", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the published shifts of the signed-in user. Employee self-service: no module role is needed. Query: "from" and "to".</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("time/my-shifts", Name = "hr.time.my-shifts")]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ShiftCellDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MyShifts(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetMyShiftsQuery(QueryDate("from"), QueryDate("to")), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.my_shifts", "My shifts", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Creates a list of onboarding tasks, each due some days after the start. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("onboarding-templates", Name = "hr.onboarding-templates.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OnboardingTemplateDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreTemplate([FromBody] JsonElement body, [FromServices] IValidator<CreateOnboardingTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var command = await HrTimeBankPayload.TemplateAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return await CreatedAsync(result, "hr.message.onboarding_template_saved", "Onboarding template saved", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Lists the onboarding checklists with their tasks, optionally of one employee ("employee_id").</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("onboarding-checklists", Name = "hr.onboarding-checklists.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<OnboardingChecklistDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Checklists(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListOnboardingChecklistsQuery(GridRequestReader.Read(Request.Query), QueryGuid("employee_id")), cancellationToken).ConfigureAwait(false);
        return await ListedAsync(result, "hr.message.onboarding_checklists", "Onboarding checklists", cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Marks an onboarding task done; the checklist is complete when no task is left open. Send an "Idempotency-Key" header to make retries safe.</summary>
    /// <param name="id">The task.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("onboarding-tasks/{id:guid}/complete", Name = "hr.onboarding-tasks.complete")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<OnboardingTaskDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> CompleteTask(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new CompleteOnboardingTaskCommand(id), cancellationToken).ConfigureAwait(false);
        return await SucceededAsync(result, "hr.message.onboarding_task_completed", "Onboarding task completed", cancellationToken).ConfigureAwait(false);
    }

    private static RequestValidationException Invalid(string field, string message) =>
        new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [field] = [message] });

    private static Guid? ParseGuid(string raw) => Guid.TryParseExact(raw, "D", out var parsed) ? parsed : null;

    private static int? ParseInt(string raw) => int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out var parsed) ? parsed : null;

    private static DateOnly? ParseDate(string raw) =>
        DateOnly.TryParseExact(raw, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed) ? parsed : null;

    private string? QueryText(string key)
    {
        var raw = Request.Query[key].ToString().Trim();
        return raw.Length == 0 ? null : raw;
    }

    private Guid? QueryGuid(string key) => Read(key, ParseGuid, $"The {key.Replace('_', ' ')} field must be a valid UUID.");

    private int? QueryInt(string key) => Read(key, ParseInt, $"The {key.Replace('_', ' ')} field must be an integer.");

    private DateOnly? QueryDate(string key) => Read(key, ParseDate, $"The {key} field must match the format Y-m-d.");

    private T? Read<T>(string key, Func<string, T?> parse, string message)
        where T : struct
    {
        var raw = Request.Query[key].ToString();
        var parsed = parse(raw);
        return raw.Length == 0 || parsed is not null ? parsed : throw Invalid(key, message);
    }

    private async Task<IActionResult> ListedAsync<T>(GridResult<T> result, string key, string fallback, CancellationToken cancellationToken)
    {
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    private async Task<IActionResult> SucceededAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private async Task<IActionResult> CreatedAsync<T>(T result, string key, string fallback, CancellationToken cancellationToken)
    {
        var message = await messages.TranslateAsync(key, fallback, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }
}
