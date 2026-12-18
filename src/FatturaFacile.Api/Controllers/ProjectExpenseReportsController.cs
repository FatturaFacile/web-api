// <copyright file="ProjectExpenseReportsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.ProjectManagement;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ProjectManagement.Expenses;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>Expense reports of employees: lines with receipts, submission and approval, module "projects".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/projects/expenses/reports")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ProjectExpenseReportsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "projects";
    private const int PerPage = 15;

    /// <summary>Lists the expense reports: the caller's own, or for managers all of them.</summary>
    /// <param name="status">Only this status.</param>
    /// <param name="mine">Only the reports of the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "projects.expense-reports.index")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExpenseReportDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] string? status, [FromQuery] bool mine, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListExpenseReportsQuery(GridRequestReader.Read(Request.Query, PerPage), string.IsNullOrEmpty(status) ? null : status, mine), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("prj.message.expense_reports", "Expense reports", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>Creates an expense report for the caller.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "projects.expense-reports.store")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseReportDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveExpenseReportCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectExpensePayload.SaveAsync(id: null, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.expense_report_saved", "Expense report saved", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Created(result, message));
    }

    /// <summary>Shows an expense report.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{reportId:guid}", Name = "projects.expense-reports.show")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ExpenseReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid reportId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetExpenseReportQuery(reportId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.expense_report", "Expense report", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Replaces the lines of a draft or rejected expense report of the caller.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{reportId:guid}", Name = "projects.expense-reports.update")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid reportId, [FromBody] JsonElement body, [FromServices] IValidator<SaveExpenseReportCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectExpensePayload.SaveAsync(reportId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.expense_report_saved", "Expense report saved", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Deletes a draft expense report of the caller.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpDelete("{reportId:guid}", Name = "projects.expense-reports.destroy")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid reportId, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteExpenseReportCommand(reportId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.expense_report_deleted", "Expense report deleted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object?>(data: null, message));
    }

    /// <summary>Sends an expense report for approval.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{reportId:guid}/submit", Name = "projects.expense-reports.submit")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit(Guid reportId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new SubmitExpenseReportCommand(reportId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.expense_report_submitted", "Expense report submitted", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Approves a submitted expense report: books its lines on their projects.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{reportId:guid}/approve", Name = "projects.expense-reports.approve")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Approve(Guid reportId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ApproveExpenseReportCommand(reportId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.expense_report_approved", "Expense report approved and booked", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Sends a submitted expense report back to the employee.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{reportId:guid}/reject", Name = "projects.expense-reports.reject")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid reportId, [FromBody] JsonElement? body, [FromServices] IValidator<RejectExpenseReportCommand> validator, CancellationToken cancellationToken)
    {
        var command = await ProjectExpensePayload.RejectAsync(reportId, body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.expense_report_rejected", "Expense report rejected", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Records that the reimbursable amount of an approved report was paid.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{reportId:guid}/mark-paid", Name = "projects.expense-reports.mark-paid")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseReportDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> MarkPaid(Guid reportId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new MarkExpenseReportPaidCommand(reportId), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.expense_report_paid", "Expense report marked as paid", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Attaches the receipt (jpg, png, webp or pdf, up to 10 MB) to a line.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="itemId">The line.</param>
    /// <param name="receipt">The uploaded file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{reportId:guid}/items/{itemId:guid}/receipt", Name = "projects.expense-reports.receipt.upload")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [Consumes("multipart/form-data")]
    [ProducesResponseType<ApiResponse<ExpenseItemDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> UploadReceipt(Guid reportId, Guid itemId, [FromForm(Name = "receipt")] IFormFile? receipt, CancellationToken cancellationToken)
    {
        var command = await ProjectExpensePayload.ReceiptAsync(reportId, itemId, receipt, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("prj.message.expense_receipt_saved", "Receipt stored", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Downloads the receipt of a line.</summary>
    /// <param name="reportId">The report.</param>
    /// <param name="itemId">The line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{reportId:guid}/items/{itemId:guid}/receipt", Name = "projects.expense-reports.receipt.download")]
    [ModuleAccess(Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadReceipt(Guid reportId, Guid itemId, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new DownloadExpenseReceiptQuery(reportId, itemId), cancellationToken).ConfigureAwait(false);
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
