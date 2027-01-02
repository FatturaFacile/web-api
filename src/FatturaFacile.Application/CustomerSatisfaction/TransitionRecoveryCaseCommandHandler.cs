// <copyright file="TransitionRecoveryCaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Changes the status of a case; resolving or closing needs the root cause and the resolution, and completes the CRM task.
/// </summary>
/// <param name="cases">The cases.</param>
/// <param name="activities">The CRM activities.</param>
/// <param name="views">The views.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TransitionRecoveryCaseCommandHandler(
    IRepository<DetractorRecoveryCase> cases,
    IRepository<CrmActivity> activities,
    SurveyAnswerViews views,
    IAuditLedger ledger,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<TransitionRecoveryCaseCommand, RecoveryCaseDto>
{
    /// <inheritdoc/>
    public Task<RecoveryCaseDto> Handle(TransitionRecoveryCaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task CompleteTaskAsync(Guid? taskId, CancellationToken cancellationToken)
    {
        if (taskId is not { } id
            || await activities.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) is not { } task
            || string.Equals(task.Status, CrmActivityStatuses.Completed, StringComparison.Ordinal))
        {
            return;
        }

        task.Status = CrmActivityStatuses.Completed;
        task.CompletedAt = clock.UtcNow;
        activities.Update(task);
    }

    private async Task MoveAsync(DetractorRecoveryCase row, TransitionRecoveryCaseCommand request, string to, CancellationToken cancellationToken)
    {
        var from = row.Status;
        if (!RecoveryWorkflow.Next(from).Contains(to, StringComparer.Ordinal))
        {
            throw SurveyErrors.InvalidTransition(from, to);
        }

        var rootCause = request.RootCauseCode ?? row.RootCauseCode;
        var summary = request.ResolutionSummary ?? row.ResolutionSummary;
        var final = RecoveryWorkflow.IsFinal(to);
        if (final && (string.IsNullOrWhiteSpace(rootCause) || string.IsNullOrWhiteSpace(summary)))
        {
            throw SurveyErrors.ResolutionRequired();
        }

        row.Status = to;
        row.RootCauseCode = rootCause;
        row.ResolutionSummary = summary;
        row.FirstContactedAt ??= string.Equals(to, RecoveryWorkflow.Open, StringComparison.Ordinal) ? null : clock.UtcNow;
        row.ResolvedAt = final ? row.ResolvedAt ?? clock.UtcNow : null;
        cases.Update(row);
        if (final)
        {
            await CompleteTaskAsync(row.CrmTaskId, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var entry = new AppendAuditEntry(
            "customer_satisfaction",
            "DETRACTOR_RECOVERY_" + to,
            "detractor_recovery_case",
            row.Id.ToString("D"),
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = from },
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = to, ["root_cause_code"] = rootCause });
        await ledger.AppendAsync(entry, cancellationToken).ConfigureAwait(false);
    }

    private async Task<RecoveryCaseDto> HandleCoreAsync(TransitionRecoveryCaseCommand request, CancellationToken cancellationToken)
    {
        var row = await cases.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SurveyErrors.CaseNotFound();
        var to = request.Status ?? row.Status;
        if (!string.Equals(row.Status, to, StringComparison.Ordinal))
        {
            await MoveAsync(row, request, to, cancellationToken).ConfigureAwait(false);
        }

        return (await views.CasesAsync([row], cancellationToken).ConfigureAwait(false))[0];
    }
}
