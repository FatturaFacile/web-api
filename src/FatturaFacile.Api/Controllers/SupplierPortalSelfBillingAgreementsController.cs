// <copyright file="SupplierPortalSelfBillingAgreementsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using Asp.Versioning;
using FatturaFacile.Api.Authorization;
using FatturaFacile.Api.SupplierPortals;
using FatturaFacile.Api.Tenancy;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using FatturaFacile.Application.SupplierPortals.SelfBilling;
using FatturaFacile.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace FatturaFacile.Api.Controllers;

/// <summary>The self-billing agreements of the company.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-portal/self-billing/agreements")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierPortalSelfBillingAgreementsController(ISender mediator) : ControllerBase
{
    /// <summary>The agreements, newest first.</summary>
    /// <param name="status">Only this status.</param>
    /// <param name="supplierId">Only this supplier.</param>
    /// <param name="fiscalRegime">Only this procedure.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "supplier-portal.self-billing.agreements.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery] string? status,
        [FromQuery(Name = "supplier_id")] Guid? supplierId,
        [FromQuery(Name = "fiscal_regime")] string? fiscalRegime,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListSelfBillingAgreementsQuery(status, supplierId, fiscalRegime, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Writes a draft agreement.</summary>
    /// <param name="input">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "supplier-portal.self-billing.agreements.store")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] SelfBillingAgreementInput input, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, ApiResponse.Success(await mediator.Send(new SaveSelfBillingAgreementCommand(Id: null, input), cancellationToken).ConfigureAwait(false)));

    /// <summary>One agreement.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "supplier-portal.self-billing.agreements.show")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSelfBillingAgreementQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Replaces a draft.</summary>
    /// <param name="id">The record.</param>
    /// <param name="input">The content.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPut("{id:guid}", Name = "supplier-portal.self-billing.agreements.update")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Update(Guid id, [FromBody] SelfBillingAgreementInput input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new SaveSelfBillingAgreementCommand(id, input), cancellationToken).ConfigureAwait(false)));

    /// <summary>Removes a draft without runs.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>No content.</returns>
    [HttpDelete("{id:guid}", Name = "supplier-portal.self-billing.agreements.destroy")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        _ = await mediator.Send(new DeleteSelfBillingAgreementCommand(id), cancellationToken).ConfigureAwait(false);
        return NoContent();
    }

    /// <summary>Hands a draft to a checker.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/submit", Name = "supplier-portal.self-billing.agreements.submit")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Submit(Guid id, CancellationToken cancellationToken) =>
        StepAsync(id, "submit", reason: null, cancellationToken);

    /// <summary>A checker activates the agreement.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/approve", Name = "supplier-portal.self-billing.agreements.approve")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Approve(Guid id, CancellationToken cancellationToken) =>
        StepAsync(id, "approve", reason: null, cancellationToken);

    /// <summary>A checker sends the agreement back to draft.</summary>
    /// <param name="id">The record.</param>
    /// <param name="input">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/reject", Name = "supplier-portal.self-billing.agreements.reject")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Reject(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SelfBillingStepInput? input, CancellationToken cancellationToken) =>
        StepAsync(id, "reject", input?.Reason, cancellationToken);

    /// <summary>Suspends the billing.</summary>
    /// <param name="id">The record.</param>
    /// <param name="input">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/suspend", Name = "supplier-portal.self-billing.agreements.suspend")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Suspend(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SelfBillingStepInput? input, CancellationToken cancellationToken) =>
        StepAsync(id, "suspend", input?.Reason, cancellationToken);

    /// <summary>Resumes a suspended agreement.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/resume", Name = "supplier-portal.self-billing.agreements.resume")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Resume(Guid id, CancellationToken cancellationToken) =>
        StepAsync(id, "resume", reason: null, cancellationToken);

    /// <summary>Ends the agreement.</summary>
    /// <param name="id">The record.</param>
    /// <param name="input">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/terminate", Name = "supplier-portal.self-billing.agreements.terminate")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Terminate(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SelfBillingStepInput? input, CancellationToken cancellationToken) =>
        StepAsync(id, "terminate", input?.Reason, cancellationToken);

    /// <summary>Records the signed acceptance handed over by the supplier.</summary>
    /// <param name="id">The record.</param>
    /// <param name="form">The evidence.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [Consumes("multipart/form-data")]
    [HttpPost("{id:guid}/acceptance", Name = "supplier-portal.self-billing.agreements.acceptance")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    [SuppressMessage("Security", "SCS0016:Controller method is potentially vulnerable to Cross Site Request Forgery (CSRF)", Justification = "Every unsafe request is checked by the CsrfProtectionMiddleware before routing.")]
    public async Task<IActionResult> Acceptance(Guid id, [FromForm] SelfBillingAcceptanceForm form, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(await SelfBillingAcceptanceForm.ReadAsync(id, form, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false)));

    /// <summary>The signed agreement.</summary>
    /// <param name="id">The agreement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/acceptance-document", Name = "supplier-portal.self-billing.agreements.acceptance-document")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AcceptanceDocument(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetSelfBillingAcceptanceDocumentQuery(id), cancellationToken).ConfigureAwait(false);
        return SelfBillingHttp.Attachment(this, file);
    }

    /// <summary>The history of the agreement.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/history", Name = "supplier-portal.self-billing.agreements.history")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> History(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListSelfBillingAgreementHistoryQuery(id), cancellationToken).ConfigureAwait(false)));

    private async Task<IActionResult> StepAsync(Guid id, string step, string? reason, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ActOnSelfBillingAgreementCommand(id, step, reason), cancellationToken).ConfigureAwait(false)));
}
