// <copyright file="SaveEightDDisciplineCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Handles <see cref="SaveEightDDisciplineCommand"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="reports">The reports.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveEightDDisciplineCommandHandler(EightDBook book, IRepository<QmcEightDReport> reports, IUnitOfWork unitOfWork)
    : IRequestHandler<SaveEightDDisciplineCommand, EightDDto>
{
    /// <inheritdoc/>
    public Task<EightDDto> Handle(SaveEightDDisciplineCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(QmcEightDReport report, SaveEightDDisciplineCommand request)
    {
        switch (request.Discipline)
        {
            case 1:
                report.LeaderId = request.LeaderId.Value;
                report.Team = EightDJson.Team(request.LeaderId.Value, request.Members);
                break;
            case 2:
                report.Problem = EightDJson.Problem(request.Answers);
                break;
            case 3:
                report.Containment = EightDJson.Containment(request.Steps, request.EffectivenessVerified.Value ?? false, request.VerifiedAt.Value);
                break;
            case 4:
                report.RootCause = EightDJson.RootCause(request.WhyChain, request.Ishikawa, request.EscapePoint.Value);
                break;
            case 5:
                report.CorrectiveNotes = request.Notes.Value;
                break;
            case 6:
                report.ValidationNotes = request.Notes.Value;
                break;
            case 7:
                report.Prevention = EightDJson.Prevention(request.Items);
                break;
            default:
                report.Closure = EightDJson.Closure(report.Closure, request.RecognitionNotes.Value);
                break;
        }
    }

    private async Task<EightDDto> HandleCoreAsync(SaveEightDDisciplineCommand request, CancellationToken cancellationToken)
    {
        var report = await book.RequireActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        if (request.Discipline > report.CurrentDiscipline)
        {
            throw QmcErrors.EightDDisciplineNotReached(request.Discipline, report.CurrentDiscipline);
        }

        Apply(report, request);
        report.Status = QmcVocabulary.InProgress;
        reports.Update(report);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(report, cancellationToken).ConfigureAwait(false);
    }
}
