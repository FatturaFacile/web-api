// <copyright file="RecordSurveyScoreCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Stores the answer of the first click and, for a detractor, opens the recovery case in the same save.
/// </summary>
/// <param name="access">The anonymous access.</param>
/// <param name="responses">The answers.</param>
/// <param name="dispatches">The invitations.</param>
/// <param name="recovery">The recovery of detractors.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordSurveyScoreCommandHandler(
    SurveyPublicAccess access,
    IRepository<SurveyResponse> responses,
    IRepository<SurveyDispatch> dispatches,
    DetractorRecovery recovery,
    IAuditLedger ledger,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordSurveyScoreCommand, SurveyScoreResult>
{
    private const int UserAgentMaxLength = 255;

    /// <inheritdoc/>
    public Task<SurveyScoreResult> Handle(RecordSurveyScoreCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SurveyResponse?> StoredAsync(Guid dispatchId, CancellationToken cancellationToken) =>
        (await responses.ListAsync(r => r.SurveyDispatchId == dispatchId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    private SurveyResponse NewAnswer(SurveyPublicLink link, RecordSurveyScoreCommand request, int score)
    {
        var (dispatch, template) = link;
        var response = new SurveyResponse
        {
            SurveyDispatchId = dispatch.Id,
            SurveyTemplateId = template.Id,
            CustomerId = dispatch.CustomerId,
            SurveyType = template.SurveyType,
            Score = score,
            NormalizedBand = SurveyScoring.Band(template.SurveyType, score),
            IsDetractor = SurveyScoring.IsDetractor(template.SurveyType, score, template.EffectiveDetractorThreshold),
            DepartmentCode = dispatch.Metadata.Dimensions.DepartmentCode,
            TechnicianId = dispatch.Metadata.Dimensions.TechnicianId,
            ProductLineCode = dispatch.Metadata.Dimensions.ProductLineCode,
            BranchCode = dispatch.Metadata.Dimensions.BranchCode,
            SubmittedVia = request.SubmittedVia ?? "landing_page",
            Locale = dispatch.Locale,
            ClientIp = request.ClientIp,
            UserAgent = request.UserAgent is { Length: > UserAgentMaxLength } agent ? agent[..UserAgentMaxLength] : request.UserAgent,
            InitialClickedAt = clock.UtcNow,
        };
        response.AssignTenant(dispatch.TenantId);
        return response;
    }

    private async Task<SurveyScoreResult> HandleCoreAsync(RecordSurveyScoreCommand request, CancellationToken cancellationToken)
    {
        var link = await access.OpenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        var scale = SurveyScale.For(link.Template.SurveyType);
        var score = request.Score.GetValueOrDefault();
        if (score < scale.Min || score > scale.Max)
        {
            throw SurveyErrors.InvalidScore(scale.Min, scale.Max);
        }

        if (await StoredAsync(link.Dispatch.Id, cancellationToken).ConfigureAwait(false) is { } existing)
        {
            return new SurveyScoreResult(SurveyAnswerViews.Response(existing), Created: false);
        }

        var response = NewAnswer(link, request, score);
        await responses.AddAsync(response, cancellationToken).ConfigureAwait(false);
        link.Dispatch.Status = SurveyVocabulary.Responded;
        link.Dispatch.RespondedAt = clock.UtcNow;
        dispatches.Update(link.Dispatch);
        var opened = response.IsDetractor
            ? await recovery.OpenAsync(response, link.Template, cancellationToken).ConfigureAwait(false)
            : null;
        try
        {
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (UniqueConstraintViolationException)
        {
            // Two clicks at once: the other one recorded the answer.
            var first = await StoredAsync(link.Dispatch.Id, cancellationToken).ConfigureAwait(false);
            if (first is null)
            {
                throw;
            }

            return new SurveyScoreResult(SurveyAnswerViews.Response(first), Created: false);
        }

        if (opened is not null)
        {
            var after = new Dictionary<string, object?>(StringComparer.Ordinal) { ["score"] = response.Score, ["priority"] = opened.Priority, ["sla_due_at"] = opened.SlaDueAt };
            var entry = new AppendAuditEntry("customer_satisfaction", "DETRACTOR_RECOVERY_OPENED", "detractor_recovery_case", opened.Id.ToString("D"), After: after);
            await ledger.AppendAsync(entry, cancellationToken).ConfigureAwait(false);
        }

        return new SurveyScoreResult(SurveyAnswerViews.Response(response), Created: true);
    }
}
