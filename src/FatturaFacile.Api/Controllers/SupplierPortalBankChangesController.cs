// <copyright file="SupplierPortalBankChangesController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>Bank detail changes of suppliers and the portal summary, module "supplier_portal".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-portal")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierPortalBankChangesController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The figures of the supplier portal.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("summary", Name = "supplier-portal.summary")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSupplierPortalSummaryQuery(), cancellationToken).ConfigureAwait(false)));

    /// <summary>The bank detail changes.</summary>
    /// <param name="status">The status.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("bank-changes", Name = "supplier-portal.bank-changes.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> BankChangesIndex([FromQuery] string? status, [FromQuery(Name = "supplier_id")] Guid? supplierId, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListBankChangesQuery(status, supplierId, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Enters a bank detail change.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("bank-changes", Name = "supplier-portal.bank-changes.store")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BankChangesStore([FromBody] SupplierBankChangeInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new CreateBankChangeCommand(input), cancellationToken).ConfigureAwait(false), StatusCodes.Status201Created).ConfigureAwait(false);

    /// <summary>One bank detail change.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("bank-changes/{id:guid}", Name = "supplier-portal.bank-changes.show")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BankChangesShow(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetBankChangeQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Records the confirmation by phone.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("bank-changes/{id:guid}/verify-callback", Name = "supplier-portal.bank-changes.verify-callback")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BankChangesVerifyCallback(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] BankChangeDecisionInput? input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new DecideBankChangeCommand(id, "verify-callback", input?.Note), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Adds an approval.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("bank-changes/{id:guid}/approve", Name = "supplier-portal.bank-changes.approve")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BankChangesApprove(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] BankChangeDecisionInput? input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new DecideBankChangeCommand(id, "approve", input?.Comment), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Rejects the change.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("bank-changes/{id:guid}/reject", Name = "supplier-portal.bank-changes.reject")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BankChangesReject(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] BankChangeDecisionInput? input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new DecideBankChangeCommand(id, "reject", input?.Reason), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Withdraws the request.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("bank-changes/{id:guid}/cancel", Name = "supplier-portal.bank-changes.cancel")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> BankChangesCancel(Guid id, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new DecideBankChangeCommand(id, "cancel", Text: null), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    private async Task<IActionResult> SavedAsync<T>(T result, int status)
    {
        var message = await messages.TranslateAsync("supplier_portal.messages.saved", "Saved", HttpContext.RequestAborted).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(result, message));
    }
}
