// <copyright file="AddEightDActionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.QualityMaintenance.Common;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>Handles <see cref="AddEightDActionCommand"/>.</summary>
/// <param name="book">The book.</param>
/// <param name="reports">The reports.</param>
/// <param name="actions">The actions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddEightDActionCommandHandler(EightDBook book, IRepository<QmcEightDReport> reports, IRepository<QmcEightDAction> actions, IUnitOfWork unitOfWork)
    : IRequestHandler<AddEightDActionCommand, EightDActionDto>
{
    /// <inheritdoc/>
    public Task<EightDActionDto> Handle(AddEightDActionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EightDActionDto> HandleCoreAsync(AddEightDActionCommand request, CancellationToken cancellationToken)
    {
        var report = await book.RequireActiveAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var discipline = request.Discipline.Value!.Value;
        var type = request.Type.Value!;
        if (discipline > report.CurrentDiscipline)
        {
            throw QmcErrors.EightDDisciplineNotReached(discipline, report.CurrentDiscipline);
        }

        if (string.Equals(type, "containment", StringComparison.Ordinal) != (discipline == 3))
        {
            throw QmcErrors.EightDActionTypeDiscipline(type, discipline);
        }

        var action = new QmcEightDAction
        {
            EightDId = report.Id,
            Discipline = discipline,
            Type = type,
            Title = request.Title.Value!,
            Description = request.Description.Value,
            AssigneeId = request.AssigneeId.Value,
            TargetDate = request.TargetDate.Value,
            EvidenceDocumentId = request.EvidenceDocumentId.Value,
            EvidenceNotes = request.EvidenceNotes.Value,
            CreatedByUserId = book.Records.UserId,
        };
        await actions.AddAsync(action, cancellationToken).ConfigureAwait(false);
        var today = await book.Records.TodayAsync(cancellationToken).ConfigureAwait(false);
        if (QualityVocabulary.ActionTypes.Contains(type, StringComparer.Ordinal))
        {
            var owner = action.AssigneeId ?? report.LeaderId ?? book.Records.UserId ?? throw QmcErrors.EightDActionNeedsOwner();
            var ncr = (await book.LinkedAsync(report.Id, cancellationToken).ConfigureAwait(false))
                .FirstOrDefault(x => QualityVocabulary.OpenStatuses.Contains(x.Status, StringComparer.Ordinal));
            var mirror = new QualityCapaAction
            {
                Type = type,
                Title = action.Title,
                Description = action.Description,
                OwnerId = owner,
                DueDate = action.TargetDate ?? report.TargetDate ?? today.AddDays(30),
            };
            await book.Capa.OpenAsync(mirror, ncr, cancellationToken).ConfigureAwait(false);
            action.CapaActionId = mirror.Id;
        }

        report.Status = QmcVocabulary.InProgress;
        reports.Update(report);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return book.Describe(action, today);
    }
}
