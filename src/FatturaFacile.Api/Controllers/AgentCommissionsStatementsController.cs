// <copyright file="AgentCommissionsStatementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.AgentCommissions;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.Statements;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The commission statements (estratto conto provvigionale) and their liquidation: draw up, approve, prepare the commission invoice or
/// self-billing data, pay, send the PDF to the agent and void. Reading follows the read ability of the module and drawing up (or
/// previewing) a statement the maintenance ability; approving, invoicing, paying, sending and voiding are settlement abilities, which
/// sales managers do not have.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The translated messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/agent-commissions/statements")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class AgentCommissionsStatementsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The message of a listing.</summary>
    public const string ListedMessage = "OK";

    /// <summary>Lists the statements of a selection, the latest period first.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of statements without their lines.</returns>
    /// <remarks>The filters are "agent_profile_id", "status", "year" (of the end of the period), "per_page" (1 to 200, default 25) and "page".</remarks>
    [HttpGet("", Name = "agent-commissions.statements.index")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<StatementDto>>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var query = new ListStatementsQuery(Query("agent_profile_id"), Query("status"), Query("year"), Query("per_page"), Query("page"));
        var page = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["current_page"] = page.CurrentPage,
            ["last_page"] = page.LastPage,
            ["per_page"] = page.PerPage,
            ["total"] = page.Total,
        };
        return Ok(ApiResponse.Success(page.Items, ListedMessage, meta));
    }

    /// <summary>Previews the statement of an agent for a period without saving anything.</summary>
    /// <param name="body">The body: "agent_profile_id", "period_start", "period_end" and, optionally, "period_type".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The summary of the statement: the totals, the fiscal figures and how many lines it would have.</returns>
    [HttpPost("preview", Name = "agent-commissions.statements.preview")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StatementPreviewDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromBody] JsonElement body, [FromServices] IValidator<PreviewStatementQuery> validator, CancellationToken cancellationToken)
    {
        var query = await AgentCommissionsPayload.PreviewStatementAsync(body, validator, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(await mediator.Send(query, cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Draws up the commission statement of an agent for a period.</summary>
    /// <param name="body">The body: "agent_profile_id", "period_start", "period_end" and, optionally, "period_type" (default "custom").</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement with its lines.</returns>
    [HttpPost("", Name = "agent-commissions.statements.store")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Manage, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StatementDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<GenerateStatementCommand> validator, CancellationToken cancellationToken)
    {
        var command = await AgentCommissionsPayload.GenerateStatementAsync(body, validator, cancellationToken).ConfigureAwait(false);
        var statement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await Message("statement_generated", "Commission statement generated.", cancellationToken).ConfigureAwait(false);
        return StatusCode(StatusCodes.Status201Created, ApiResponse.Success(statement, message));
    }

    /// <summary>Shows a statement with its lines.</summary>
    /// <param name="id">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement with its lines.</returns>
    [HttpGet("{id:guid}", Name = "agent-commissions.statements.show")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType<ApiResponse<StatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var statement = await mediator.Send(new GetStatementQuery(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement));
    }

    /// <summary>Downloads a statement as a PDF, in the language of the request.</summary>
    /// <param name="id">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The PDF file "statement-{number}.pdf".</returns>
    [HttpGet("{id:guid}/pdf", Name = "agent-commissions.statements.pdf")]
    [ModuleAccess(AgentCommissionsModule.Name)]
    [ModuleAccess(AgentCommissionsModule.View)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pdf(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetStatementPdfQuery(id), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>Approves a draft statement.</summary>
    /// <param name="id">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The approved statement.</returns>
    [HttpPost("{id:guid}/approve", Name = "agent-commissions.statements.approve")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Settle, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken)
    {
        var statement = await mediator.Send(new ApproveStatementCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement, await Message("statement_approved", "Statement approved.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Voids a draft or approved statement and gives its lines back to the ledger.</summary>
    /// <param name="id">The statement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The voided statement.</returns>
    [HttpPost("{id:guid}/void", Name = "agent-commissions.statements.void")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Settle, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Void(Guid id, CancellationToken cancellationToken)
    {
        var statement = await mediator.Send(new VoidStatementCommand(id), cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement, await Message("statement_voided", "Statement voided.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>Prepares the commission invoice (parcella) or the self-billing data of an approved statement.</summary>
    /// <param name="id">The statement.</param>
    /// <param name="body">The body, which may be empty: "date" of the document (today by default).</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement, invoiced, with the number and the data of the document.</returns>
    [HttpPost("{id:guid}/self-billing", Name = "agent-commissions.statements.self-billing")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Settle, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SelfBilling(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<PrepareSelfBillingCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await AgentCommissionsPayload.PrepareSelfBillingAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var statement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await Message("statement_invoiced", "Commission invoice / self-billing data prepared.", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement, message));
    }

    /// <summary>Settles an approved or invoiced statement; the payout is refused while a cash-basis collection is no longer reconciled.</summary>
    /// <param name="id">The statement.</param>
    /// <param name="body">The body, which may be empty: "reference" and "paid_on".</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settled statement.</returns>
    [HttpPost("{id:guid}/pay", Name = "agent-commissions.statements.pay")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Settle, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Pay(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<PayStatementCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await AgentCommissionsPayload.PayStatementAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var statement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement, await Message("statement_paid", "Statement settled.", cancellationToken).ConfigureAwait(false)));
    }

    /// <summary>E-mails the PDF of the statement to the agent.</summary>
    /// <param name="id">The statement.</param>
    /// <param name="body">The body, which may be empty: "recipient" (the e-mail of the agent by default) and "locale" ("it", "en", "de" or "fr").</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The statement, with the dispatch noted.</returns>
    [HttpPost("{id:guid}/send", Name = "agent-commissions.statements.send")]
    [ModuleAccess(AgentCommissionsModule.Name, ModuleAccessLevel.Write)]
    [ModuleAccess(AgentCommissionsModule.Settle, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<StatementDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Send(
        Guid id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] JsonElement? body,
        [FromServices] IValidator<SendStatementCommand> validator,
        CancellationToken cancellationToken)
    {
        var command = await AgentCommissionsPayload.SendStatementAsync(id, JsonBody.OrEmpty(body), validator, cancellationToken).ConfigureAwait(false);
        var statement = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(statement, await Message("statement_sent", "Statement sent to the agent.", cancellationToken).ConfigureAwait(false)));
    }

    private Task<string> Message(string key, string fallback, CancellationToken cancellationToken) =>
        messages.TranslateAsync("agent_commissions.messages." + key, fallback, cancellationToken);

    private string? Query(string name) => Request.Query.TryGetValue(name, out var values) ? values.ToString() : null;
}
