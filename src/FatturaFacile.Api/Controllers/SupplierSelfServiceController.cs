// <copyright file="SupplierSelfServiceController.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Asp.Versioning;
using FatturaFacile.Api.Hosting;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Portal;
using FatturaFacile.Api.SupplierPortals;
using FatturaFacile.Application.Responses;
using FatturaFacile.Application.SupplierPortals;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FatturaFacile.Api.Controllers;

/// <summary>What a signed-in supplier does about itself. Anonymous for the application: the bearer supplier session is checked in every handler.</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-self-service")]
[Produces("application/json")]
[AllowAnonymous]
public sealed class SupplierSelfServiceController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The profile, requirements and documents.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("me", Name = "supplier-self-service.me")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Me(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSupplierProfileViewQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>The profile.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("profile", Name = "supplier-self-service.profile")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Profile(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSupplierProfileViewQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>The change requests.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("profile-changes", Name = "supplier-self-service.profile-changes.index")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Changes(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOwnProfileChangesQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>The bank detail changes of the supplier.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("bank-changes", Name = "supplier-self-service.bank-changes.index")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> BankChanges(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOwnBankChangesQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Asks for a bank detail change.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("bank-changes", Name = "supplier-self-service.bank-changes.store")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RequestBankChange([FromBody] SupplierBankChangeInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new RequestOwnBankChangeCommand(PortalHttpRequest.BearerToken(Request), input, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false), StatusCodes.Status201Created).ConfigureAwait(false);

    /// <summary>The own activity.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("activity", Name = "supplier-self-service.activity")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Activity(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOwnSupplierActivityQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Registers the company data.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("registration", Name = "supplier-self-service.registration")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Register([FromBody] RegistrationInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new SubmitRegistrationCommand(PortalHttpRequest.BearerToken(Request), input ?? new RegistrationInput(), SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Asks for a change.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("profile-changes", Name = "supplier-self-service.profile-changes.store")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RequestChange([FromBody] ProfileChangeInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new RequestProfileChangeCommand(PortalHttpRequest.BearerToken(Request), input, SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false), StatusCodes.Status201Created).ConfigureAwait(false);

    /// <summary>Submits a document.</summary>
    /// <param name="form">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("documents", Name = "supplier-self-service.documents.store")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Submit([FromForm] SupplierDocumentForm form, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new SubmitPortalDocumentCommand(PortalHttpRequest.BearerToken(Request), await SupplierDocumentForm.ReadAsync(form, cancellationToken).ConfigureAwait(false), SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false), StatusCodes.Status201Created).ConfigureAwait(false);

    /// <summary>Hands the onboarding to the buyer.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("submit-for-review", Name = "supplier-self-service.submit-for-review")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SubmitForReview(CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new SubmitForReviewCommand(PortalHttpRequest.BearerToken(Request), SupplierPortalHttp.Client(HttpContext)), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Gets the required documents with the state of each.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("compliance", Name = "supplier-self-service.compliance")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Compliance(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOwnComplianceQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Gets the own vendor rating with hints on how to improve it.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("vendor-rating", Name = "supplier-self-service.vendor-rating")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> VendorRating(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOwnVendorRatingQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Gets the compliance dossier.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("dossier", Name = "supplier-self-service.dossier")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Dossier(CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetOwnDossierQuery(PortalHttpRequest.BearerToken(Request)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Gets what was sent for a requirement.</summary>
    /// <param name="requirementId">The requirement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("dossier/requirements/{requirementId:guid}/history", Name = "supplier-self-service.dossier.history")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DossierHistory(Guid requirementId, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListOwnDossierHistoryQuery(PortalHttpRequest.BearerToken(Request), requirementId), cancellationToken).ConfigureAwait(false)));

    /// <summary>Downloads one of the own documents.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("dossier/documents/{id:guid}/file", Name = "supplier-self-service.dossier.file")]
    [EnableRateLimiting(RateLimitingSettings.SupplierPortalPolicy)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DossierFile(Guid id, CancellationToken cancellationToken)
    {
        var file = await mediator.Send(new GetOwnDossierFileQuery(PortalHttpRequest.BearerToken(Request), id), cancellationToken).ConfigureAwait(false);
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(file.Content.ToArray(), file.ContentType, file.FileName);
    }

    private async Task<IActionResult> SavedAsync<T>(T result, int status)
    {
        var message = await messages.TranslateAsync("supplier_portal.messages.saved", "Saved", HttpContext.RequestAborted).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(result, message));
    }
}
