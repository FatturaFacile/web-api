// <copyright file="SupplierPortalSelfBillingRunsController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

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

/// <summary>The billing runs of the company.</summary>
/// <param name="mediator">The mediator.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-portal/self-billing/runs")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierPortalSelfBillingRunsController(ISender mediator) : ControllerBase
{
    /// <summary>The runs, newest first.</summary>
    /// <param name="status">Only this status.</param>
    /// <param name="agreementId">Only this agreement.</param>
    /// <param name="supplierId">Only this supplier.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet(Name = "supplier-portal.self-billing.runs.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index(
        [FromQuery] string? status,
        [FromQuery(Name = "agreement_id")] Guid? agreementId,
        [FromQuery(Name = "supplier_id")] Guid? supplierId,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage,
        CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListSelfBillingRunsQuery(status, agreementId, supplierId, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>What a run would bill; nothing is written.</summary>
    /// <param name="input">The agreement, period and sources.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("preview", Name = "supplier-portal.self-billing.runs.preview")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Preview([FromBody] SelfBillingRunInput input, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new PreviewSelfBillingRunQuery(input), cancellationToken).ConfigureAwait(false)));

    /// <summary>Creates a draft run.</summary>
    /// <param name="input">The agreement, period and sources.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost(Name = "supplier-portal.self-billing.runs.store")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Create([FromBody] SelfBillingRunInput input, CancellationToken cancellationToken) =>
        StatusCode(StatusCodes.Status201Created, ApiResponse.Success(await mediator.Send(new CreateSelfBillingRunCommand(input), cancellationToken).ConfigureAwait(false)));

    /// <summary>One run with its lines.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}", Name = "supplier-portal.self-billing.runs.show")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSelfBillingRunQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Numbers the document and builds its files.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/generate", Name = "supplier-portal.self-billing.runs.generate")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Generate(Guid id, CancellationToken cancellationToken) =>
        StepAsync(new ActOnSelfBillingRunCommand(id, "generate", Reason: null, Outcome: null, Message: null), cancellationToken);

    /// <summary>Builds the files again under the same number.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/regenerate", Name = "supplier-portal.self-billing.runs.regenerate")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Regenerate(Guid id, CancellationToken cancellationToken) =>
        StepAsync(new ActOnSelfBillingRunCommand(id, "regenerate", Reason: null, Outcome: null, Message: null), cancellationToken);

    /// <summary>Sends the document to SDI or publishes it to the supplier.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/issue", Name = "supplier-portal.self-billing.runs.issue")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Issue(Guid id, CancellationToken cancellationToken) =>
        StepAsync(new ActOnSelfBillingRunCommand(id, "issue", Reason: null, Outcome: null, Message: null), cancellationToken);

    /// <summary>Cancels a run and releases its sources.</summary>
    /// <param name="id">The record.</param>
    /// <param name="input">The reason.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/cancel", Name = "supplier-portal.self-billing.runs.cancel")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> Cancel(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SelfBillingStepInput? input, CancellationToken cancellationToken) =>
        StepAsync(new ActOnSelfBillingRunCommand(id, "cancel", input?.Reason, Outcome: null, Message: null), cancellationToken);

    /// <summary>Records what SDI answered.</summary>
    /// <param name="id">The record.</param>
    /// <param name="input">The outcome.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpPost("{id:guid}/sdi-outcome", Name = "supplier-portal.self-billing.runs.sdi-outcome")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public Task<IActionResult> SdiOutcome(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SelfBillingSdiOutcomeInput? input, CancellationToken cancellationToken) =>
        StepAsync(new ActOnSelfBillingRunCommand(id, "sdi-outcome", Reason: null, input?.Outcome, input?.Message), cancellationToken);

    /// <summary>The history of the run.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The response.</returns>
    [HttpGet("{id:guid}/history", Name = "supplier-portal.self-billing.runs.history")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> History(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListSelfBillingRunHistoryQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>A stored file of the run.</summary>
    /// <param name="id">The run.</param>
    /// <param name="format">xml, pdf or json.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file.</returns>
    [HttpGet("{id:guid}/download/{format:regex(^(xml|pdf|json)$)}", Name = "supplier-portal.self-billing.runs.download")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(Guid id, string format, CancellationToken cancellationToken) =>
        SelfBillingHttp.Attachment(this, await mediator.Send(new DownloadSelfBillingRunQuery(id, format), cancellationToken).ConfigureAwait(false));

    private async Task<IActionResult> StepAsync(ActOnSelfBillingRunCommand command, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(command, cancellationToken).ConfigureAwait(false)));
}
