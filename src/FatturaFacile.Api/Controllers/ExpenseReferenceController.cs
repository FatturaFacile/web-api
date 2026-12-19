// <copyright file="ExpenseReferenceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.ExpenseManagement;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.ExpenseManagement;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>The reference data, previews and checks of expense management: categories, policies, vehicle rates, the balance of an employee and the policy violations.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/expense-management")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class ExpenseReferenceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const string Module = "expense_management";
    private const string ListedKey = "expense_management.message.listed";
    private const string ListedText = "Expense data loaded.";

    /// <summary>Reads the categories, enumerations, jurisdiction and employees a client needs.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("lookups", Name = "expense-management.lookups")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ExpenseLookupsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Lookups(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetExpenseLookupsQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(ListedKey, ListedText, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the cost-per-kilometre rates of the ACI and TCS tables (source, vehicle_code, fuel, vehicle_class, q and on_date narrow the list).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("aci-rates", Name = "expense-management.aci-rates")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExpenseAciRateDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AciRates(CancellationToken cancellationToken)
    {
        var query = new ListAciRatesQuery(
            Raw("source"),
            Raw("vehicle_code"),
            Raw("fuel"),
            Raw("vehicle_class"),
            Raw("q"),
            DateOnly.TryParseExact(Raw("on_date"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var day) ? day : null);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(ListedKey, ListedText, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the expense policies and their limits.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("policies", Name = "expense-management.policies")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExpensePolicyDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Policies(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListPoliciesQuery(), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(ListedKey, ListedText, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Reads the open reports, unpaid approvals and advances of an employee (a manager may ask for another employee with employee_id).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("balance", Name = "expense-management.balance")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<ExpenseBalanceDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Balance(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetExpenseBalanceQuery(QueryGuids.Read(Raw("employee_id"))), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(ListedKey, ListedText, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Lists the expense lines with policy violations, paginated (report_id, severity, employee_id, page and per_page narrow the list).</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("policy-violations", Name = "expense-management.policy-violations")]
    [ModuleAccess(Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<ExpenseViolationRowDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PolicyViolations(CancellationToken cancellationToken)
    {
        var query = new ListPolicyViolationsQuery(
            QueryGuids.Read(Raw("report_id")),
            Raw("severity"),
            QueryGuids.Read(Raw("employee_id")),
            Number("page", fallback: 1) ?? 1,
            Number("per_page", fallback: null));
        var page = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(ListedKey, ListedText, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(page, message));
    }

    /// <summary>Quotes the reimbursement of a journey before it is claimed.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("mileage-claims/quote", Name = "expense-management.mileage.quote")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpenseMileageQuoteDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> QuoteMileage([FromBody] JsonElement body, [FromServices] IValidator<QuoteMileageQuery> validator, CancellationToken cancellationToken)
    {
        var query = await ExpensePayload.QuoteAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(ListedKey, ListedText, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    /// <summary>Calculates the per-diem allowance of a trip before it is claimed.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("per-diems/preview", Name = "expense-management.per-diems.preview")]
    [ModuleAccess(Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<ExpensePerDiemPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PreviewPerDiem([FromBody] JsonElement body, [FromServices] IValidator<PreviewPerDiemQuery> validator, CancellationToken cancellationToken)
    {
        var query = await ExpensePayload.PerDiemAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync(ListedKey, ListedText, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(result, message));
    }

    private string Raw(string key) => Request.Query[key].ToString();

    private int? Number(string key, int? fallback)
    {
        var raw = Raw(key);
        var parsed = int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value) ? value : 0;
        return string.IsNullOrWhiteSpace(raw) ? fallback : parsed;
    }
}
