// <copyright file="OnboardingHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;
using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The ESG and compliance qualification workflow (Laravel "SupplierOnboardingService").</summary>
/// <param name="suppliers">The supplier access.</param>
/// <param name="vault">The vault.</param>
/// <param name="onboardings">The onboardings.</param>
/// <param name="answers">The answers.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="access">The role gate.</param>
/// <param name="audit">The audit ledger.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OnboardingHandlers(
    SupplierAccess suppliers,
    SupplierVault vault,
    IRepository<SupplierOnboarding> onboardings,
    IRepository<SupplierOnboardingAnswer> answers,
    OnboardingPresenter presenter,
    SupplierMasterAccess access,
    SupplierComplianceAudit audit,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetOnboardingQuery, OnboardingDto?>,
      IRequestHandler<StartOnboardingCommand, OnboardingDto>,
      IRequestHandler<SaveOnboardingAnswersCommand, OnboardingDto>,
      IRequestHandler<SubmitOnboardingCommand, OnboardingDto>,
      IRequestHandler<DecideOnboardingCommand, OnboardingDto>
{
    private static readonly string[] OpenStatuses = ["draft", "in_progress", "submitted"];
    private static readonly string[] EditableStatuses = ["draft", "in_progress", "rejected"];
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    /// <inheritdoc/>
    public Task<OnboardingDto?> Handle(GetOnboardingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetOnboardingCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OnboardingDto> Handle(StartOnboardingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return StartOnboardingCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OnboardingDto> Handle(SaveOnboardingAnswersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SaveOnboardingAnswersCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OnboardingDto> Handle(SubmitOnboardingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SubmitOnboardingCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<OnboardingDto> Handle(DecideOnboardingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DecideOnboardingCoreAsync(request, cancellationToken);
    }

    private static void EnsureEditable(SupplierOnboarding onboarding)
    {
        if (!EditableStatuses.Contains(onboarding.Status, StringComparer.Ordinal))
        {
            throw ProcurementErrors.RuleViolation("status", "The questionnaire can no longer be edited.");
        }
    }

    private static HashSet<Guid> Answered(IEnumerable<SupplierOnboardingAnswer> held) =>
        [.. held.Where(a => a.Score is not null).Select(a => a.QuestionId)];

    private async Task<SupplierOnboarding?> LatestAsync(Guid supplierId, CancellationToken cancellationToken)
    {
        var rows = await onboardings.ListAsync(o => o.SupplierId == supplierId, cancellationToken).ConfigureAwait(false);
        var latest = rows.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id).FirstOrDefault();
        return latest is null ? null : await onboardings.GetByIdAsync(latest.Id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<(Supplier Supplier, SupplierOnboarding Onboarding)> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var onboarding = await onboardings.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierMasterErrors.OnboardingMissing();
        var supplier = await suppliers.RequireEditableAsync(onboarding.SupplierId, cancellationToken).ConfigureAwait(false);
        return (supplier, onboarding);
    }

    private async Task QualifyAsync(Supplier supplier, string status, CancellationToken cancellationToken)
    {
        var today = await vault.TodayAsync(cancellationToken).ConfigureAwait(false);
        supplier.Qualify(status, supplier.QualificationReviewDate, today);
    }

    private async Task RefreshAsync(
        SupplierOnboarding onboarding,
        Supplier supplier,
        IReadOnlyList<SupplierOnboardingAnswer> held,
        CancellationToken cancellationToken)
    {
        var (pillars, overall) = EsgScoring.Summarise(held.ToDictionary(a => a.QuestionId, a => a.Score));
        var state = await vault.ReadAsync(supplier, cancellationToken).ConfigureAwait(false);
        var answered = Answered(held);
        var required = EsgCatalog.Questions.Where(q => q.IsRequired).ToList();
        var requiredAnswered = required.Count(q => answered.Contains(q.Id));
        onboarding.PillarScores = JsonSerializer.Serialize(pillars, Json);
        onboarding.OverallScore = held.Count == 0 ? null : overall;
        onboarding.Checklist = JsonSerializer.Serialize(
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["documents_collected"] = state.BlockingIssues.Count == 0,
                ["questionnaire_completed"] = requiredAnswered == required.Count,
                ["required_answered"] = requiredAnswered,
                ["required_total"] = required.Count,
                ["compliance_review"] = string.Equals(onboarding.Status, "approved", StringComparison.Ordinal) || string.Equals(onboarding.Status, "rejected", StringComparison.Ordinal),
            },
            Json);
    }

    private async Task<OnboardingDto> CommitAsync(SupplierOnboarding onboarding, string action, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["supplier_id"] = onboarding.SupplierId,
            ["status"] = onboarding.Status,
            ["overall_score"] = onboarding.OverallScore,
        };
        await audit.RecordAsync(action, nameof(SupplierOnboarding), onboarding.Id, values, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(onboarding, cancellationToken).ConfigureAwait(false);
    }

    private async Task<OnboardingDto?> GetOnboardingCoreAsync(GetOnboardingQuery request, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var latest = await LatestAsync(supplier.Id, cancellationToken).ConfigureAwait(false);
        return latest is null ? null : await presenter.PresentAsync(latest, cancellationToken).ConfigureAwait(false);
    }

    private async Task<OnboardingDto> StartOnboardingCoreAsync(StartOnboardingCommand request, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.RequireEditableAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var open = await LatestAsync(supplier.Id, cancellationToken).ConfigureAwait(false);
        if (open is not null && OpenStatuses.Contains(open.Status, StringComparer.Ordinal))
        {
            return await presenter.PresentAsync(open, cancellationToken).ConfigureAwait(false);
        }

        var created = new SupplierOnboarding { SupplierId = supplier.Id, QuestionnaireId = EsgCatalog.Id };
        await onboardings.AddAsync(created, cancellationToken).ConfigureAwait(false);
        await QualifyAsync(supplier, SupplierQualificationStatuses.InQualification, cancellationToken).ConfigureAwait(false);
        await RefreshAsync(created, supplier, [], cancellationToken).ConfigureAwait(false);
        return await CommitAsync(created, "SUPPLIER_ONBOARDING_STARTED", cancellationToken).ConfigureAwait(false);
    }

    private async Task<OnboardingDto> SaveOnboardingAnswersCoreAsync(SaveOnboardingAnswersCommand request, CancellationToken cancellationToken)
    {
        var (supplier, onboarding) = await RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        EnsureEditable(onboarding);
        var questions = EsgCatalog.Questions.ToDictionary(q => q.Id);
        var id = onboarding.Id;
        var held = (await answers.ListAsync(a => a.OnboardingId == id, cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.QuestionId);
        foreach (var input in request.Answers!)
        {
            if (!questions.TryGetValue(input.QuestionId!.Value, out var question))
            {
                throw ProcurementErrors.RuleViolation("answers", "A question does not belong to the questionnaire.");
            }

            var answer = held.TryGetValue(question.Id, out var existing)
                ? await answers.GetByIdAsync(existing.Id, cancellationToken).ConfigureAwait(false)
                : null;
            if (answer is null)
            {
                answer = new SupplierOnboardingAnswer { OnboardingId = id, QuestionId = question.Id };
                await answers.AddAsync(answer, cancellationToken).ConfigureAwait(false);
                held[question.Id] = answer;
            }

            var values = EsgScoring.Values(input.Value);
            answer.Value = JsonSerializer.Serialize(values, Json);
            answer.EvidenceAttachmentId = input.EvidenceAttachmentId;
            answer.Score = EsgScoring.Score(question, values, input.EvidenceAttachmentId is not null);
            held[question.Id] = answer;
        }

        onboarding.Status = "in_progress";
        onboardings.Update(onboarding);
        await RefreshAsync(onboarding, supplier, [.. held.Values], cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await presenter.PresentAsync(onboarding, cancellationToken).ConfigureAwait(false);
    }

    private async Task<OnboardingDto> SubmitOnboardingCoreAsync(SubmitOnboardingCommand request, CancellationToken cancellationToken)
    {
        var (supplier, onboarding) = await RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        EnsureEditable(onboarding);
        var id = onboarding.Id;
        var held = await answers.ListAsync(a => a.OnboardingId == id, cancellationToken).ConfigureAwait(false);
        var answered = Answered(held);
        if (EsgCatalog.Questions.Any(q => q.IsRequired && !answered.Contains(q.Id)))
        {
            throw ProcurementErrors.RuleViolation("answers", "Answer every required question before submitting.");
        }

        var evidence = held.Where(a => a.EvidenceAttachmentId is not null).Select(a => a.QuestionId).ToHashSet();
        if (EsgCatalog.Questions.Any(q => q.RequiresEvidence && answered.Contains(q.Id) && !evidence.Contains(q.Id)))
        {
            throw ProcurementErrors.RuleViolation("answers", "Attach the evidence required by the questionnaire.");
        }

        await RefreshAsync(onboarding, supplier, held, cancellationToken).ConfigureAwait(false);
        onboarding.Status = "submitted";
        onboarding.SubmittedAt = clock.UtcNow;
        onboarding.SubmittedBy = currentUser.UserId;
        onboardings.Update(onboarding);
        return await CommitAsync(onboarding, "SUPPLIER_ONBOARDING_SUBMITTED", cancellationToken).ConfigureAwait(false);
    }

    private async Task<OnboardingDto> DecideOnboardingCoreAsync(DecideOnboardingCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync("decide", cancellationToken).ConfigureAwait(false);
        var (supplier, onboarding) = await RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(onboarding.Status, "submitted", StringComparison.Ordinal))
        {
            throw ProcurementErrors.RuleViolation("status", "Only a submitted onboarding can be decided.");
        }

        var approve = string.Equals(request.Decision, "approve", StringComparison.Ordinal);
        var now = clock.UtcNow;
        var digestSource = string.Create(CultureInfo.InvariantCulture, $"{onboarding.Id}|{supplier.Id}|{request.Decision}|{currentUser.UserId}|{now:O}|{onboarding.OverallScore}|{onboarding.PillarScores}");
        onboarding.Status = approve ? "approved" : "rejected";
        onboarding.DecidedAt = now;
        onboarding.DecidedBy = currentUser.UserId;
        onboarding.DecisionNotes = request.Notes;
        onboarding.Signoff = JsonSerializer.Serialize(
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["decision"] = request.Decision,
                ["decided_by"] = currentUser.UserId,
                ["decided_at"] = now,
                ["ip"] = request.IpAddress,
                ["user_agent"] = request.UserAgent,
                ["overall_score"] = onboarding.OverallScore,
                ["digest"] = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(digestSource))),
            },
            Json);
        onboardings.Update(onboarding);
        await QualifyAsync(supplier, approve ? SupplierQualificationStatuses.Qualified : SupplierQualificationStatuses.Prospect, cancellationToken).ConfigureAwait(false);
        return await CommitAsync(onboarding, approve ? "SUPPLIER_ONBOARDING_APPROVED" : "SUPPLIER_ONBOARDING_REJECTED", cancellationToken).ConfigureAwait(false);
    }
}
