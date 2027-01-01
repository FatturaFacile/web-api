// <copyright file="SupplierQualificationHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The qualification checklist and the assessments of suppliers.</summary>
/// <param name="store">The qualification tables.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="onboardings">The onboardings.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="context">The acting user, clock and paging.</param>
public sealed class SupplierQualificationHandlers(
    SupplierQualificationStore store,
    IRepository<Supplier> suppliers,
    IRepository<SupplierPortalOnboarding> onboardings,
    SupplierActivityRecorder activity,
    SupplierPortalContext context)
    : IRequestHandler<ListQualificationCriteriaQuery, IReadOnlyList<QualificationCriterionDto>>,
      IRequestHandler<SaveQualificationCriterionCommand, QualificationCriterionDto>,
      IRequestHandler<ListQualificationAssessmentsQuery, GridPagedResult<QualificationAssessmentDto>>,
      IRequestHandler<GetQualificationAssessmentQuery, QualificationAssessmentDto>,
      IRequestHandler<StartQualificationAssessmentCommand, QualificationAssessmentDto>,
      IRequestHandler<RecordQualificationScoresCommand, QualificationAssessmentDto>,
      IRequestHandler<CompleteQualificationAssessmentCommand, QualificationAssessmentDto>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<QualificationCriterionDto>> Handle(ListQualificationCriteriaQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ListAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<QualificationCriterionDto> Handle(SaveQualificationCriterionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SaveAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<GridPagedResult<QualificationAssessmentDto>> Handle(ListQualificationAssessmentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = store.Assessments.Query();
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(a => a.SupplierId == supplierId);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            query = query.Where(a => a.Status == request.Status);
        }

        return context.Paging.PageAsync<SupplierQualificationAssessment, QualificationAssessmentDto>(
            query.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id),
            request.Page,
            request.PerPage,
            rows => store.PresentAsync(rows, cancellationToken),
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<QualificationAssessmentDto> Handle(GetQualificationAssessmentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetAsync(request.Id, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<QualificationAssessmentDto> Handle(StartQualificationAssessmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return StartAsync(request.Input, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<QualificationAssessmentDto> Handle(RecordQualificationScoresCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RecordAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<QualificationAssessmentDto> Handle(CompleteQualificationAssessmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return CompleteAsync(request.Id, cancellationToken);
    }

    private static void RequireDraft(SupplierQualificationAssessment assessment)
    {
        if (!string.Equals(assessment.Status, SupplierPortalVocabulary.Draft, StringComparison.Ordinal))
        {
            throw SupplierPortalErrors.Invalid("assessment_completed", "status", "It has been completed and cannot be changed.");
        }
    }

    private async Task<IReadOnlyList<QualificationCriterionDto>> ListAsync(ListQualificationCriteriaQuery request, CancellationToken cancellationToken)
    {
        var rows = await store.Criteria.ListAsync(request.ActiveOnly ? c => c.IsActive : null, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(c => c.SortOrder).ThenBy(c => c.Code, StringComparer.Ordinal).Select(SupplierQualificationScoring.ToDto)];
    }

    private async Task<QualificationCriterionDto> SaveAsync(SaveQualificationCriterionCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var criterion = request.Id is { } id
            ? await store.Criteria.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("criterion")
            : new SupplierQualificationCriterion { MaxScore = 5, IsActive = true };

        var code = input.Code ?? criterion.Code;
        var criterionId = criterion.Id;
        if (await store.Criteria.AnyAsync(c => c.Code == code && c.Id != criterionId, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Invalid("code_taken", "code", "The code is already in use.");
        }

        criterion.Code = code;
        criterion.Name = input.Name ?? criterion.Name;
        criterion.Description = input.Description ?? criterion.Description;
        criterion.Weight = input.Weight ?? criterion.Weight;
        criterion.MaxScore = input.MaxScore ?? criterion.MaxScore;
        criterion.IsActive = input.IsActive ?? criterion.IsActive;
        criterion.SortOrder = input.SortOrder ?? criterion.SortOrder;
        if (request.Id is null)
        {
            await store.Criteria.AddAsync(criterion, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            store.Criteria.Update(criterion);
        }

        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierQualificationScoring.ToDto(criterion);
    }

    private async Task<QualificationAssessmentDto> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        var assessment = await AssessmentAsync(id, cancellationToken).ConfigureAwait(false);
        var views = await store.PresentAsync([assessment], cancellationToken).ConfigureAwait(false);
        return views[0];
    }

    private async Task<SupplierQualificationAssessment> AssessmentAsync(Guid id, CancellationToken cancellationToken) =>
        await store.Assessments.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("assessment");

    private async Task<QualificationAssessmentDto> StartAsync(QualificationAssessmentInput input, CancellationToken cancellationToken)
    {
        var supplierId = input.SupplierId ?? Guid.Empty;
        var supplier = await suppliers.GetByIdAsync(supplierId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("supplier");
        if (input.OnboardingId is { } onboardingId
            && !await onboardings.AnyAsync(o => o.Id == onboardingId && o.SupplierId == supplierId, cancellationToken).ConfigureAwait(false))
        {
            throw SupplierPortalErrors.Missing("onboarding");
        }

        var assessment = new SupplierQualificationAssessment
        {
            SupplierId = supplier.Id,
            OnboardingId = input.OnboardingId,
            Status = SupplierPortalVocabulary.Draft,
            AssessedBy = context.UserId,
            Notes = input.Notes,
        };
        assessment.AssignTenant(supplier.TenantId);
        await store.Assessments.AddAsync(assessment, cancellationToken).ConfigureAwait(false);
        await ApplyScoresAsync(assessment, input.Scores ?? [], cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await GetAsync(assessment.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<QualificationAssessmentDto> RecordAsync(RecordQualificationScoresCommand request, CancellationToken cancellationToken)
    {
        var assessment = await AssessmentAsync(request.Id, cancellationToken).ConfigureAwait(false);
        RequireDraft(assessment);
        if (!string.IsNullOrWhiteSpace(request.Input.Notes))
        {
            assessment.Notes = request.Input.Notes;
            store.Assessments.Update(assessment);
        }

        await ApplyScoresAsync(assessment, request.Input.Scores ?? [], cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await GetAsync(assessment.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task ApplyScoresAsync(SupplierQualificationAssessment assessment, IReadOnlyList<QualificationScoreInput> inputs, CancellationToken cancellationToken)
    {
        if (inputs.Count == 0)
        {
            return;
        }

        var criteria = (await store.Criteria.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var existing = (await store.Scores.ListAsync(s => s.AssessmentId == assessment.Id, cancellationToken).ConfigureAwait(false)).ToList();
        foreach (var input in inputs)
        {
            if (!criteria.TryGetValue(input.CriterionId, out var criterion))
            {
                throw SupplierPortalErrors.Invalid("criterion_unknown", "scores", "A score names a criterion that does not exist or is not active.");
            }

            if (input.Score > criterion.MaxScore)
            {
                throw SupplierPortalErrors.Invalid("score_out_of_range", "scores", "A score is above the highest score of its criterion.");
            }

            var score = existing.Find(s => s.CriterionId == criterion.Id);
            if (score is null)
            {
                score = new SupplierQualificationScore { AssessmentId = assessment.Id, CriterionId = criterion.Id, Score = input.Score, Notes = input.Notes };
                score.AssignTenant(assessment.TenantId);
                await store.Scores.AddAsync(score, cancellationToken).ConfigureAwait(false);
                existing.Add(score);
            }
            else
            {
                score.Score = input.Score;
                score.Notes = input.Notes;
                store.Scores.Update(score);
            }
        }
    }

    private async Task<QualificationAssessmentDto> CompleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var assessment = await AssessmentAsync(id, cancellationToken).ConfigureAwait(false);
        RequireDraft(assessment);
        var criteria = await store.Criteria.ListAsync(c => c.IsActive, cancellationToken).ConfigureAwait(false);
        if (criteria.Count == 0)
        {
            throw SupplierPortalErrors.Invalid("criteria_missing", "status", "Define the qualification criteria first.");
        }

        var scores = (await store.Scores.ListAsync(s => s.AssessmentId == id, cancellationToken).ConfigureAwait(false))
            .ToDictionary(s => s.CriterionId, s => s.Score);
        if (criteria.Any(c => !scores.ContainsKey(c.Id)))
        {
            throw SupplierPortalErrors.Invalid("scores_missing", "scores", "Score every criterion before completing.");
        }

        var total = SupplierQualificationScoring.WeightedScore(criteria, scores);
        var (band, outcome) = SupplierQualificationScoring.BandOf(total);
        assessment.Status = SupplierPortalVocabulary.Completed;
        assessment.TotalScore = total;
        assessment.Band = band;
        assessment.Outcome = outcome;
        assessment.AssessedBy = context.UserId ?? assessment.AssessedBy;
        assessment.CompletedAt = context.Now;
        store.Assessments.Update(assessment);
        await activity.BuyerAsync(assessment.SupplierId, "SUPPLIER_QUALIFICATION_SCORED", "assessment", assessment.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await GetAsync(assessment.Id, cancellationToken).ConfigureAwait(false);
    }
}
