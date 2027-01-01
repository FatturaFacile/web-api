// <copyright file="SupplierPortalOnboardingsController.cs" company="Fattura Facile">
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

/// <summary>Portal onboardings and document requirements, module "supplier_portal".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-portal")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierPortalOnboardingsController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The onboardings.</summary>
    /// <param name="status">The status.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="country">The country.</param>
    /// <param name="search">Part of the supplier name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("onboardings", Name = "supplier-portal.onboardings.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Index([FromQuery] string? status, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, [FromQuery] string? country, [FromQuery] string? search, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListSupplierOnboardingsQuery(status, page, perPage, country, search), cancellationToken).ConfigureAwait(false)));

    /// <summary>Invites a supplier.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("onboardings", Name = "supplier-portal.onboardings.store")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Store([FromBody] InviteSupplierInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new InviteSupplierOnboardingCommand(input?.SupplierId ?? Guid.Empty, input?.InvitationEmail, input?.Country ?? string.Empty), cancellationToken).ConfigureAwait(false), StatusCodes.Status201Created).ConfigureAwait(false);

    /// <summary>One onboarding.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("onboardings/{id:guid}", Name = "supplier-portal.onboardings.show")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Show(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSupplierOnboardingQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Approves the supplier.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("onboardings/{id:guid}/approve", Name = "supplier-portal.onboardings.approve")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Approve(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OnboardingActionInput? input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new MoveSupplierOnboardingCommand(id, "approve", input?.Reason, input?.Notes), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Rejects the supplier.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("onboardings/{id:guid}/reject", Name = "supplier-portal.onboardings.reject")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Reject(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OnboardingActionInput? input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new MoveSupplierOnboardingCommand(id, "reject", input?.Reason, input?.Notes), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Blocks the supplier.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("onboardings/{id:guid}/block", Name = "supplier-portal.onboardings.block")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> Block(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OnboardingActionInput? input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new MoveSupplierOnboardingCommand(id, "block", input?.Reason, input?.Notes), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Asks for documents.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("onboardings/{id:guid}/request-documents", Name = "supplier-portal.onboardings.request-documents")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RequestDocuments(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OnboardingActionInput? input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new MoveSupplierOnboardingCommand(id, "request-documents", input?.Reason, input?.Notes), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Starts the review.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("onboardings/{id:guid}/start-review", Name = "supplier-portal.onboardings.start-review")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> StartReview(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OnboardingActionInput? input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new MoveSupplierOnboardingCommand(id, "start-review", input?.Reason, input?.Notes), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Sends the access link again.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("onboardings/{id:guid}/portal-access", Name = "supplier-portal.onboardings.portal-access")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> PortalAccess(Guid id, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] OnboardingActionInput? input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new MoveSupplierOnboardingCommand(id, "portal-access", input?.Reason, input?.Notes), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>The requirements.</summary>
    /// <param name="country">The country.</param>
    /// <param name="active">1 for active ones only.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("document-requirements", Name = "supplier-portal.document-requirements.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Requirements([FromQuery] string? country, [FromQuery] string? active, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListDocumentRequirementsQuery(country, string.Equals(active, "1", StringComparison.Ordinal) || string.Equals(active, "true", StringComparison.Ordinal)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Creates a requirement.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("document-requirements", Name = "supplier-portal.document-requirements.store")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> CreateRequirement([FromBody] DocumentRequirementInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new SaveDocumentRequirementCommand(Id: null, input), cancellationToken).ConfigureAwait(false), StatusCodes.Status201Created).ConfigureAwait(false);

    /// <summary>Changes a requirement.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPut("document-requirements/{id:guid}", Name = "supplier-portal.document-requirements.update")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> UpdateRequirement(Guid id, [FromBody] DocumentRequirementInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new SaveDocumentRequirementCommand(id, input), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Adds the usual requirements of a country.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("document-requirements/seed-defaults", Name = "supplier-portal.document-requirements.seed-defaults")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SeedDefaults([FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] SeedRequirementsInput? input, CancellationToken cancellationToken) =>
        Ok(new { Created = (await mediator.Send(new SeedDocumentRequirementsCommand(input?.Country ?? string.Empty), cancellationToken).ConfigureAwait(false)).Count });

    private async Task<IActionResult> SavedAsync<T>(T result, int status)
    {
        var message = await messages.TranslateAsync("supplier_portal.messages.saved", "Saved", HttpContext.RequestAborted).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(result, message));
    }
}
