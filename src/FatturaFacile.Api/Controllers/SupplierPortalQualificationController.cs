// <copyright file="SupplierPortalQualificationController.cs" company="Fattura Facile">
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

namespace FatturaFacile.Api.Controllers;

/// <summary>Supplier qualification, checks and risk flags, module "supplier_portal".</summary>
/// <param name="mediator">The mediator.</param>
/// <param name="messages">The messages.</param>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/supplier-portal")]
[Produces("application/json")]
[RequireTenantContext]
public sealed class SupplierPortalQualificationController(ISender mediator, ResourceMessages messages) : ControllerBase
{
    /// <summary>The checklist.</summary>
    /// <param name="active">1 for active ones only.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("qualification-criteria", Name = "supplier-portal.qualification-criteria.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> QualificationCriteriaIndex([FromQuery] string? active, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new ListQualificationCriteriaQuery(string.Equals(active, "1", StringComparison.Ordinal) || string.Equals(active, "true", StringComparison.Ordinal)), cancellationToken).ConfigureAwait(false)));

    /// <summary>Adds a criterion.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("qualification-criteria", Name = "supplier-portal.qualification-criteria.store")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> QualificationCriteriaStore([FromBody] QualificationCriterionInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new SaveQualificationCriterionCommand(Id: null, input), cancellationToken).ConfigureAwait(false), StatusCodes.Status201Created).ConfigureAwait(false);

    /// <summary>Changes a criterion.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPut("qualification-criteria/{id:guid}", Name = "supplier-portal.qualification-criteria.update")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> QualificationCriteriaUpdate(Guid id, [FromBody] QualificationCriterionInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new SaveQualificationCriterionCommand(id, input), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>The assessments.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="status">The status.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("qualification-assessments", Name = "supplier-portal.qualification-assessments.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> QualificationAssessmentsIndex([FromQuery(Name = "supplier_id")] Guid? supplierId, [FromQuery] string? status, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListQualificationAssessmentsQuery(supplierId, status, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Opens a draft assessment.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("qualification-assessments", Name = "supplier-portal.qualification-assessments.store")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> QualificationAssessmentsStore([FromBody] QualificationAssessmentInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new StartQualificationAssessmentCommand(input), cancellationToken).ConfigureAwait(false), StatusCodes.Status201Created).ConfigureAwait(false);

    /// <summary>One assessment.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("qualification-assessments/{id:guid}", Name = "supplier-portal.qualification-assessments.show")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> QualificationAssessmentsShow(Guid id, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetQualificationAssessmentQuery(id), cancellationToken).ConfigureAwait(false)));

    /// <summary>Records scores.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPut("qualification-assessments/{id:guid}/scores", Name = "supplier-portal.qualification-assessments.scores")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> QualificationAssessmentsScores(Guid id, [FromBody] QualificationScoresInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new RecordQualificationScoresCommand(id, input), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>Completes an assessment.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("qualification-assessments/{id:guid}/complete", Name = "supplier-portal.qualification-assessments.complete")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> QualificationAssessmentsComplete(Guid id, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new CompleteQualificationAssessmentCommand(id), cancellationToken).ConfigureAwait(false), StatusCodes.Status200OK).ConfigureAwait(false);

    /// <summary>The risk flags, the riskiest first.</summary>
    /// <param name="level">The level.</param>
    /// <param name="minLevel">This level and above.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("risk", Name = "supplier-portal.risk.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RiskIndex([FromQuery] string? level, [FromQuery(Name = "min_level")] string? minLevel, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListSupplierRisksQuery(level, minLevel, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>The risk of a supplier, recalculated now.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("suppliers/{supplierId:guid}/risk", Name = "supplier-portal.risk.show")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RiskShow(Guid supplierId, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Success(await mediator.Send(new GetSupplierRiskQuery(supplierId), cancellationToken).ConfigureAwait(false)));

    /// <summary>Recalculates every risk flag.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("risk/recalculate", Name = "supplier-portal.risk.recalculate")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> RiskRecalculate(CancellationToken cancellationToken) =>
        Ok(new { Evaluated = await mediator.Send(new RecalculateSupplierRisksCommand(), cancellationToken).ConfigureAwait(false) });

    /// <summary>The verifications.</summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="checkType">The kind.</param>
    /// <param name="result">The result.</param>
    /// <param name="page">The page.</param>
    /// <param name="perPage">The page size.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpGet("checks", Name = "supplier-portal.checks.index")]
    [ModuleAccess(SupplierPortalVocabulary.Module)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ChecksIndex([FromQuery(Name = "supplier_id")] Guid? supplierId, [FromQuery(Name = "check_type")] string? checkType, [FromQuery] string? result, [FromQuery] int? page, [FromQuery(Name = "per_page")] int? perPage, CancellationToken cancellationToken) =>
        Ok(ApiResponse.Paged(await mediator.Send(new ListSupplierChecksQuery(supplierId, checkType, result, page, perPage), cancellationToken).ConfigureAwait(false)));

    /// <summary>Records a verification.</summary>
    /// <param name="input">The request body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task with the response.</returns>
    [HttpPost("checks", Name = "supplier-portal.checks.store")]
    [ModuleAccess(SupplierPortalVocabulary.Module, ModuleAccessLevel.Write)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ChecksStore([FromBody] SupplierCheckInput input, CancellationToken cancellationToken) =>
        await SavedAsync(await mediator.Send(new RecordSupplierCheckCommand(input), cancellationToken).ConfigureAwait(false), StatusCodes.Status201Created).ConfigureAwait(false);

    private async Task<IActionResult> SavedAsync<T>(T result, int status)
    {
        var message = await messages.TranslateAsync("supplier_portal.messages.saved", "Saved", HttpContext.RequestAborted).ConfigureAwait(false);
        return StatusCode(status, ApiResponse.Success(result, message));
    }
}
