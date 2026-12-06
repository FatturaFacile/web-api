// <copyright file="LedgerAccountsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Grid;
using FatturaFacile.Api.Ledger;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Accounts;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Enums;
using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace FatturaFacile.Api.Controllers;

/// <summary>
/// The chart of accounts (Laravel "ChartOfAccountController", module "ledger"): accounts with an unlimited hierarchy, the tree,
/// the move of an account and the export. Reading needs the read level of the module, every change the write level.
/// </summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The localized messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route(GeneralLedgerModule.Route)]
[Produces("application/json")]
[RequireTenantContext]
public sealed class LedgerAccountsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    private const int DefaultPerPage = 50;

    /// <summary>
    /// Lists the accounts by code ("type", "active", "postable", "template_code", "search", grid protocol, "per_page" default 50).
    /// </summary>
    /// <param name="type">The account type filter.</param>
    /// <param name="active">The active flag filter ("1", "true", "on" or "yes" mean true).</param>
    /// <param name="postable">The postable flag filter.</param>
    /// <param name="templateCode">The template filter.</param>
    /// <param name="search">The case-insensitive match on the code, the name or the statutory code.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page or the column values.</returns>
    [HttpGet("accounts", Name = "general-ledger.accounts.index")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LedgerAccountDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery(Name = "type")] string? type,
        [FromQuery(Name = "active")] string? active,
        [FromQuery(Name = "postable")] string? postable,
        [FromQuery(Name = "template_code")] string? templateCode,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var query = new ListLedgerAccountsQuery(
            GridRequestReader.Read(Request.Query, DefaultPerPage),
            type,
            QueryFlags.Parse(active),
            QueryFlags.Parse(postable),
            templateCode,
            search);
        var result = await mediator.Send(query, cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return Ok(ApiResponse.Values(result.Values!));
        }

        var message = await messages.TranslateAsync("general_ledger.messages.accounts_retrieved", "Accounts retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Paged(result.Page!, message));
    }

    /// <summary>
    /// Creates an account. Send an "Idempotency-Key" header to make retries safe.
    /// </summary>
    /// <param name="body">The account fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The created account.</returns>
    [HttpPost("accounts", Name = "general-ledger.accounts.store")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LedgerAccountDto>>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] JsonElement body, [FromServices] IValidator<SaveLedgerAccountCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LedgerAccountPayload.Parse(body).EnsureTypesAsync(id: null, validator, cancellationToken).ConfigureAwait(false);
        var account = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.account_created", "Account created successfully", cancellationToken).ConfigureAwait(false);
        return CreatedAtRoute("general-ledger.accounts.show", new { id = account.Id, version = "1" }, ApiResponse.Created(account, message));
    }

    /// <summary>
    /// Exports the chart of accounts and the mappings ("format" xlsx, csv or xml, "template_code", "active").
    /// </summary>
    /// <param name="format">The format; any other value means xlsx.</param>
    /// <param name="templateCode">The template filter.</param>
    /// <param name="active">The active flag filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("accounts/export", Name = "general-ledger.accounts.export")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Export(
        [FromQuery(Name = "format")] string? format,
        [FromQuery(Name = "template_code")] string? templateCode,
        [FromQuery(Name = "active")] string? active,
        CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new ExportLedgerAccountsQuery(format, templateCode, QueryFlags.Parse(active)), cancellationToken).ConfigureAwait(false);
        Response.Headers.CacheControl = "no-store, max-age=0";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    /// <summary>
    /// Gets an account with its breadcrumbs, its mappings and whether it carries postings.
    /// </summary>
    /// <param name="id">The account identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The account.</returns>
    [HttpGet("accounts/{id:guid}", Name = "general-ledger.accounts.show")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<LedgerAccountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken)
    {
        var detail = await mediator.Send(new GetLedgerAccountQuery(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.account_retrieved", "Account retrieved successfully", cancellationToken).ConfigureAwait(false);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["breadcrumbs"] = detail.Breadcrumbs,
            ["has_postings"] = detail.HasPostings,
        };
        return Ok(ApiResponse.Success(detail.Account, message, meta));
    }

    /// <summary>
    /// Updates an account: the account code, the type and the normal balance are required; the other fields are changed when sent.
    /// The type, the normal balance and the code of an account that carries postings cannot change (409).
    /// </summary>
    /// <param name="id">The account identifier.</param>
    /// <param name="body">The account fields.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The updated account.</returns>
    [HttpPut("accounts/{id:guid}", Name = "general-ledger.accounts.update")]
    [HttpPatch("accounts/{id:guid}")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LedgerAccountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<SaveLedgerAccountCommand> validator, CancellationToken cancellationToken)
    {
        var command = await LedgerAccountPayload.Parse(body).EnsureTypesAsync(id, validator, cancellationToken).ConfigureAwait(false);
        var account = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.account_updated", "Account updated successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(account, message));
    }

    /// <summary>
    /// Moves an account under a new parent, or to the top level when "parent_account_id" is null. A move that would make the
    /// account its own ancestor is refused (422).
    /// </summary>
    /// <param name="id">The account identifier.</param>
    /// <param name="body">The new parent.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The moved account.</returns>
    [HttpPost("accounts/{id:guid}/move", Name = "general-ledger.accounts.move")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<LedgerAccountDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Move(Guid id, [FromBody] JsonElement body, [FromServices] IValidator<MoveLedgerAccountCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var parent = reader.ReadGuid(body, "parent_account_id");
        var command = await reader.EnsureTypesAsync(new MoveLedgerAccountCommand(id, parent.Value), validator, cancellationToken).ConfigureAwait(false);
        var account = await mediator.Send(command, cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.account_moved", "Account moved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(account, message));
    }

    /// <summary>
    /// Deletes an account; refused (409) when it carries postings, has sub-accounts or is a default posting account.
    /// </summary>
    /// <param name="id">The account identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>An envelope without data.</returns>
    [HttpDelete("accounts/{id:guid}", Name = "general-ledger.accounts.destroy")]
    [ModuleAccess(GeneralLedgerModule.Code, ModuleAccessLevel.Write)]
    [ProducesResponseType<ApiResponse<object>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Destroy(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteLedgerAccountCommand(id), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.account_deleted", "Account deleted successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success<object>(data: null, message));
    }

    /// <summary>
    /// Gets the hierarchical chart of accounts ("template_code", "type", "active", "search") with totals and the localized UI copy.
    /// </summary>
    /// <param name="templateCode">The template filter.</param>
    /// <param name="type">The account type filter.</param>
    /// <param name="active">The active flag filter.</param>
    /// <param name="search">The text that keeps the matching accounts and their ancestors.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tree.</returns>
    [HttpGet("accounts-tree", Name = "general-ledger.accounts.tree")]
    [ModuleAccess(GeneralLedgerModule.Code)]
    [ProducesResponseType<ApiResponse<IReadOnlyList<LedgerAccountTreeNodeDto>>>(StatusCodes.Status200OK)]
    public async Task<IActionResult> Tree(
        [FromQuery(Name = "template_code")] string? templateCode,
        [FromQuery(Name = "type")] string? type,
        [FromQuery(Name = "active")] string? active,
        [FromQuery(Name = "search")] string? search,
        CancellationToken cancellationToken)
    {
        var tree = await mediator.Send(new GetLedgerAccountTreeQuery(RequestLocale.Current(), templateCode, type, QueryFlags.Parse(active), search), cancellationToken).ConfigureAwait(false);
        var message = await messages.TranslateAsync("general_ledger.messages.account_tree_retrieved", "Chart of accounts tree retrieved successfully", cancellationToken).ConfigureAwait(false);
        return Ok(ApiResponse.Success(tree.Roots, message, tree.Meta.ToMeta()));
    }
}
