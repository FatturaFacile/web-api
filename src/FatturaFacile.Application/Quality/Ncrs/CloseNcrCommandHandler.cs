// <copyright file="CloseNcrCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.Quality.Procedures;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Handles <see cref="CloseNcrCommand"/>.</summary>
/// <param name="book">The NCR book.</param>
/// <param name="register">The non-conformity register.</param>
/// <param name="approver">The sign-off check.</param>
/// <param name="analyses">The root cause analyses.</param>
/// <param name="findings">The audit findings.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseNcrCommandHandler(
    NcrBook book,
    NonconformityBook register,
    ProcedureApproverAccess approver,
    IRepository<QualityRootCauseAnalysis> analyses,
    IRepository<QualityAuditFinding> findings,
    IUnitOfWork unitOfWork) : IRequestHandler<CloseNcrCommand, NcrDto>
{
    /// <inheritdoc />
    public Task<NcrDto> Handle(CloseNcrCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NcrDto> HandleCoreAsync(CloseNcrCommand request, CancellationToken cancellationToken)
    {
        var record = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        await approver.EnsureCanApproveAsync(cancellationToken).ConfigureAwait(false);
        if (!string.Equals(NcrVocabulary.StatusOf(record.Status, record.Disposition), NcrVocabulary.Dispositioned, StringComparison.Ordinal))
        {
            throw InspectionErrors.NcrNotDispositioned();
        }

        var actions = await register.ActionsAsync(record.Id, cancellationToken).ConfigureAwait(false);
        var unsettled = actions.Where(a => !QualityVocabulary.SettledActionStatuses.Contains(a.Status, StringComparer.Ordinal)).Select(a => a.Number).ToList();
        if (unsettled.Count > 0)
        {
            throw QualityErrors.ActionsUnsettled(string.Join(", ", unsettled));
        }

        await EnsureInvestigatedAsync(record, cancellationToken).ConfigureAwait(false);
        record.Status = QualityVocabulary.Closed;
        record.ClosedAt = register.UtcNow;
        record.ClosedBy = register.UserId;
        var id = record.Id;
        foreach (var finding in await findings.ListAsync(f => f.NonconformityId == id, cancellationToken).ConfigureAwait(false))
        {
            finding.Status = QualityVocabulary.Closed;
            findings.Update(finding);
        }

        await book.RecordAsync(record, "closed", "QI_NCR_CLOSED", cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(record);
    }

    private async Task EnsureInvestigatedAsync(QualityNonconformity record, CancellationToken cancellationToken)
    {
        var id = record.Id;
        if (string.Equals(record.Severity, QualityVocabulary.Critical, StringComparison.Ordinal)
            && !await analyses.AnyAsync(a => a.NonconformityId == id && a.Method == QualityVocabulary.EightD && a.Status == QualityVocabulary.Concluded, cancellationToken).ConfigureAwait(false))
        {
            throw InspectionErrors.CriticalNcrRequiresEightD();
        }
    }
}
