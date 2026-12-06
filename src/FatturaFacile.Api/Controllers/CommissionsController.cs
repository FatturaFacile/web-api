// <copyright file="CommissionsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Invoicing;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.Sales.Commissions;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// Sales targets, attainment, commission statements and their accrual (Laravel "SalesCommissionController", module
/// "invoicing"). Changing anything needs a commission manager (owner, admin, accountant or sales manager); the other members
/// only read their own statements and targets.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/invoicing")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class CommissionsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>
    /// Sets the accounts of the commission accrual (403 unless the user manages commissions). Send an "Idempotency-Key" header
    /// to make retries safe.
    /// </summary>
    /// <param name="body">The "expense_account_id" and "payable_account_id".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings.</returns>
    [HttpPut("commission-settings", Name = "invoicing.commission-settings.save")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CommissionSettingsDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SaveSettings([FromBody] JsonElement body, [FromServices] IValidator<SaveCommissionSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CommissionSettingsPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var settings = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(settings, await TextAsync("settings_saved", "Commission settings saved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Lists the commission statements, latest period first ("status" and "sales_representative_id" filters, grid protocol):
    /// every statement for a commission manager, the own ones for the other members.
    /// </summary>
    /// <param name="status">The exact status filter.</param>
    /// <param name="salesRepresentativeId">Restricts the statements to a representative.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("commission-statements", Name = "invoicing.commission-statements.index")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<CommissionStatementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Statements([FromQuery] string? status, [FromQuery(Name = "sales_representative_id")] string? salesRepresentativeId, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new ListCommissionStatementsQuery(GridRequestReader.Read(Request.Query), status, QueryGuids.Read(salesRepresentativeId)), cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await TextAsync("statements_listed", "Commission statements retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Gathers the accrued commissions of a representative for a period into a draft statement (403 unless the user manages
    /// commissions, 404 without a known representative, 422 without accrued commissions). Send an "Idempotency-Key" header
    /// to make retries safe.
    /// </summary>
    /// <param name="body">The "sales_representative_id", "from" and "to".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement with its commissions.</returns>
    [HttpPost("commission-statements", Name = "invoicing.commission-statements.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CommissionStatementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreStatement([FromBody] JsonElement body, [FromServices] IValidator<CreateCommissionStatementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CommissionStatementPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var statement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(statement, await TextAsync("statement_created", "Commission statement created", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Approves a draft statement and tries to accrue it in the ledger: a refusal of the ledger is stored on the statement
    /// while the approval stands (403 unless the user manages commissions, 422 when it is not a draft). Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The statement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    [HttpPost("commission-statements/{id:guid}/approve", Name = "invoicing.commission-statements.approve")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CommissionStatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var statement = await mediator.Send(new ApproveCommissionStatementCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement, await TextAsync("statement_approved", "Commission statement approved", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Accrues in the ledger a statement that waits for it: a refusal answers 422 with the reason (403 unless the user manages
    /// commissions, 422 when the statement is not waiting). Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The statement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    [HttpPost("commission-statements/{id:guid}/post", Name = "invoicing.commission-statements.post")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CommissionStatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Post(Guid id, CancellationToken cancellationToken)
    {
        var statement = await mediator.Send(new PostCommissionStatementCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement, await TextAsync("statement_posted", "Commission statement posted", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Records that an approved statement was paid (403 unless the user manages commissions, 422 when it is not approved).
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="id">The statement identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement.</returns>
    [HttpPost("commission-statements/{id:guid}/paid", Name = "invoicing.commission-statements.paid")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CommissionStatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> MarkPaid(Guid id, CancellationToken cancellationToken)
    {
        var statement = await mediator.Send(new MarkCommissionStatementPaidCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement, await TextAsync("statement_paid", "Commission statement marked as paid", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Creates a commission for each issued invoice of the period that carries an agent, once; the invoices in another
    /// currency than the accounting one are counted and left out (403 unless the user manages commissions). Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The "from" and "to" dates.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of commissions accrued and of invoices skipped.</returns>
    [HttpPost("commissions/accrue", Name = "invoicing.commissions.accrue")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<CommissionAccrualDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Accrue([FromBody] JsonElement body, [FromServices] IValidator<AccrueCommissionsCommand> validator, CancellationToken cancellationToken)
    {
        var command = await CommissionAccrualPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var outcome = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(outcome, await TextAsync("accrued", "Commissions accrued", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Sets the net sales expected of a representative or of a team in a period (403 unless the user manages commissions).
    /// Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The target fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created target.</returns>
    [HttpPost("sales-targets", Name = "invoicing.sales-targets.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesTargetDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreTarget([FromBody] JsonElement body, [FromServices] IValidator<SaveSalesTargetCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SalesTargetPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var target = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(target, await TextAsync("target_created", "Sales target created", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Compares the targets touching a period with the net sales of the issued invoices; credit notes count against them. A
    /// commission manager sees every target, the other members the own and the own team ones.
    /// </summary>
    /// <param name="from">The first day of the period ("Y-m-d", required).</param>
    /// <param name="to">The last day of the period ("Y-m-d", required, not before "from").</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The attainment of each target.</returns>
    [HttpGet("sales-targets/attainment", Name = "invoicing.sales-targets.attainment")]
    [ModuleAccess(SalesOrdersController.Module)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<SalesTargetAttainmentDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Attainment([FromQuery] string? from, [FromQuery] string? to, CancellationToken cancellationToken)
    {
        var rows = await mediator.Send(new GetSalesTargetAttainmentQuery(from, to), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(rows, await TextAsync("attainment", "Sales target attainment retrieved successfully", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>
    /// Creates a sales team and puts representatives in it (403 unless the user manages commissions). Send an
    /// "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The "name" and the "sales_representative_ids".</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created team.</returns>
    [HttpPost("sales-teams", Name = "invoicing.sales-teams.store")]
    [ModuleAccess(SalesOrdersController.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<SalesTeamDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StoreTeam([FromBody] JsonElement body, [FromServices] IValidator<CreateSalesTeamCommand> validator, CancellationToken cancellationToken)
    {
        var command = await SalesTeamPayload.Parse(body).EnsureTypesAsync(validator, cancellationToken).ConfigureAwait(false);
        var team = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(team, await TextAsync("team_created", "Sales team created", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> TextAsync(string key, string english, CancellationToken cancellationToken) =>
        messages.TranslateAsync("commissions.messages." + key, english, cancellationToken);
}
