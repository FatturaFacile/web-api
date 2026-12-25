// <copyright file="DeleteJournalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="DeleteJournalCommand"/>.</summary>
/// <param name="journals">The journals.</param>
/// <param name="lines">The lines.</param>
/// <param name="views">The views.</param>
/// <param name="journalViews">The journalViews.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class DeleteJournalCommandHandler(IRepository<EliminationJournal> journals, IRepository<EliminationJournalLine> lines, PerimeterViews views, GroupJournalViews journalViews, PerimeterAuditor auditor, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteJournalCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteJournalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteJournalCommand request, CancellationToken cancellationToken)
    {
        var journal = await journalViews.RequireAsync(request.JournalId, cancellationToken).ConfigureAwait(false);
        var perimeter = await views.RequireOpenAsync(journal.PerimeterId, cancellationToken).ConfigureAwait(false);
        if (journal.IsAutomatic)
        {
            throw GroupConsolidationErrors.JournalIsAutomatic();
        }

        foreach (var line in await lines.ListAsync(l => l.JournalId == journal.Id, cancellationToken).ConfigureAwait(false))
        {
            lines.Remove(line);
        }

        journals.Remove(journal);
        await auditor.RecordAsync(perimeter.Id, "journal_deleted", new { journal = journal.Number }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
