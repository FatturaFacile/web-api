// <copyright file="AdvanceEightDReportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Application.QualityMaintenance.Inspections;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Handles <see cref="AdvanceEightDReportCommand"/>; reaching D8 needs the approve grant.</summary>
/// <param name="book">The book.</param>
/// <param name="reports">The reports.</param>
/// <param name="approvers">The approver access.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AdvanceEightDReportCommandHandler(EightDBook book, IRepository<QmcEightDReport> reports, QmcApproverAccess approvers, IUnitOfWork unitOfWork)
    : IRequestHandler<AdvanceEightDReportCommand, EightDDto>
{
    private const int Last = 8;

    /// <inheritdoc/>
    public Task<EightDDto> Handle(AdvanceEightDReportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EightDDto> HandleCoreAsync(AdvanceEightDReportCommand request, CancellationToken cancellationToken)
    {
        var report = await book.RequireActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var current = report.CurrentDiscipline;
        if (current >= Last)
        {
            throw QmcErrors.EightDLastDiscipline();
        }

        var actions = await book.ActionsAsync(report.Id, cancellationToken).ConfigureAwait(false);
        if (!EightDRules.IsComplete(report, actions, current))
        {
            throw QmcErrors.EightDDisciplineIncomplete(current);
        }

        if (current + 1 == Last)
        {
            await approvers.EnsureCanApproveAsync(cancellationToken).ConfigureAwait(false);
        }

        report.CurrentDiscipline = current + 1;
        report.Status = QmcVocabulary.InProgress;
        reports.Update(report);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = current, ["to"] = current + 1 };
        await book.Records.Journal.AuditAsync("QMC_EIGHT_D_ADVANCED", nameof(QmcEightDReport), report.Id, details, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
