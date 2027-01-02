// <copyright file="SurveyAnswerViews.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Builds the views of the answers and of the recovery cases.
/// </summary>
/// <param name="templates">The rules.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="responses">The answers.</param>
/// <param name="cases">The cases.</param>
/// <param name="directory">The accounts of the members.</param>
/// <param name="clock">The clock.</param>
public sealed class SurveyAnswerViews(
    IRepository<SurveyTemplate> templates,
    IRepository<Contact> contacts,
    IRepository<SurveyResponse> responses,
    IRepository<DetractorRecoveryCase> cases,
    IMemberDirectory directory,
    IDateTimeProvider clock)
{
    /// <summary>The view of an answer without the related names, as the public page receives it.</summary>
    /// <param name="response">The answer.</param>
    /// <returns>The view.</returns>
    public static SurveyResponseDto Response(SurveyResponse response)
    {
        ArgumentNullException.ThrowIfNull(response);
        return new SurveyResponseDto
        {
            Id = response.Id,
            SurveyDispatchId = response.SurveyDispatchId,
            SurveyTemplateId = response.SurveyTemplateId,
            CustomerId = response.CustomerId,
            SurveyType = response.SurveyType,
            Score = response.Score,
            NormalizedBand = response.NormalizedBand,
            IsDetractor = response.IsDetractor,
            CommentText = response.CommentText,
            HasVoice = response.VoicePath is not null,
            VoiceDurationSeconds = response.VoiceDurationSeconds,
            VoiceTranscript = response.VoiceTranscript,
            SentimentScore = response.SentimentScore,
            SentimentLabel = response.SentimentLabel,
            SentimentTopics = response.SentimentTopics,
            DepartmentCode = response.DepartmentCode,
            TechnicianId = response.TechnicianId,
            ProductLineCode = response.ProductLineCode,
            BranchCode = response.BranchCode,
            SubmittedVia = response.SubmittedVia,
            Locale = response.Locale,
            InitialClickedAt = response.InitialClickedAt,
            CommentUpdatedAt = response.CommentUpdatedAt,
        };
    }

    /// <summary>The views of answers with rule, customer and case.</summary>
    /// <param name="rows">The answers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views in the same order.</returns>
    public Task<IReadOnlyList<SurveyResponseDto>> ResponsesAsync(IReadOnlyList<SurveyResponse> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return ResponsesCoreAsync(rows, cancellationToken);
    }

    /// <summary>The views of cases with customer, owners and answer.</summary>
    /// <param name="rows">The cases.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views in the same order.</returns>
    public Task<IReadOnlyList<RecoveryCaseDto>> CasesAsync(IReadOnlyList<DetractorRecoveryCase> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return CasesCoreAsync(rows, cancellationToken);
    }

    private static RecoveryCaseDto Case(DetractorRecoveryCase row, SurveyResponseDto? response, IReadOnlyDictionary<Guid, string> names, DateTime now) => new()
    {
        Id = row.Id,
        SurveyResponseId = row.SurveyResponseId,
        CustomerId = row.CustomerId,
        CustomerName = response?.CustomerName,
        AccountManagerName = row.AssignedAccountManagerId is { } manager ? names.GetValueOrDefault(manager) : null,
        SupportLeadName = row.AssignedSupportLeadId is { } lead ? names.GetValueOrDefault(lead) : null,
        AssignedAccountManagerId = row.AssignedAccountManagerId,
        AssignedSupportLeadId = row.AssignedSupportLeadId,
        CrmTaskId = row.CrmTaskId,
        Priority = row.Priority,
        Status = row.Status,
        NextStatuses = RecoveryWorkflow.Next(row.Status),
        SlaDueAt = row.SlaDueAt,
        SlaBreached = row.IsSlaBreached(now),
        FirstContactedAt = row.FirstContactedAt,
        ResolvedAt = row.ResolvedAt,
        ChurnRiskUpdated = row.ChurnRiskUpdated,
        PreviousChurnRisk = row.PreviousChurnRisk,
        NewChurnRisk = row.NewChurnRisk,
        ResolutionSummary = row.ResolutionSummary,
        RootCauseCode = row.RootCauseCode,
        Response = response,
        CreatedAt = row.CreatedAt,
    };

    private async Task<IReadOnlyList<SurveyResponseDto>> ResponsesCoreAsync(IReadOnlyList<SurveyResponse> rows, CancellationToken cancellationToken)
    {
        var templateIds = rows.Select(r => r.SurveyTemplateId).Distinct().ToList();
        var customerIds = rows.Select(r => r.CustomerId).Distinct().ToList();
        var responseIds = rows.Select(r => r.Id).ToList();
        var codes = (await templates.ListAsync(t => templateIds.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id, t => t.Code);
        var names = (await contacts.ListAsync(c => customerIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id, c => c.DisplayName);
        var opened = (await cases.ListAsync(c => responseIds.Contains(c.SurveyResponseId), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.SurveyResponseId, c => c.Id);
        return
        [
            .. rows.Select(r => Response(r) with
            {
                TemplateCode = codes.GetValueOrDefault(r.SurveyTemplateId),
                CustomerName = names.GetValueOrDefault(r.CustomerId),
                RecoveryCaseId = opened.TryGetValue(r.Id, out var caseId) ? caseId : null,
            }),
        ];
    }

    private async Task<IReadOnlyList<RecoveryCaseDto>> CasesCoreAsync(IReadOnlyList<DetractorRecoveryCase> rows, CancellationToken cancellationToken)
    {
        var responseIds = rows.Select(r => r.SurveyResponseId).ToList();
        var answers = await responses.ListAsync(r => responseIds.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        var views = (await ResponsesCoreAsync(answers, cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        var userIds = rows.SelectMany(r => new[] { r.AssignedAccountManagerId, r.AssignedSupportLeadId }).OfType<Guid>().Distinct().ToList();
        var names = (await directory.ListAsync(userIds, cancellationToken).ConfigureAwait(false)).ToDictionary(a => a.Id, a => a.Name);
        return [.. rows.Select(r => Case(r, views.GetValueOrDefault(r.SurveyResponseId), names, clock.UtcNow))];
    }
}
