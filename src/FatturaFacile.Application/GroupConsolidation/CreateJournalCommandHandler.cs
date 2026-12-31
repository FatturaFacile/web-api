// <copyright file="CreateJournalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Handles <see cref="CreateJournalCommand"/>.</summary>
/// <param name="journals">The journals.</param>
/// <param name="lines">The lines.</param>
/// <param name="nodes">The nodes.</param>
/// <param name="views">The views.</param>
/// <param name="journalViews">The journalViews.</param>
/// <param name="auditor">The auditor.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class CreateJournalCommandHandler(IRepository<EliminationJournal> journals, IRepository<EliminationJournalLine> lines, IRepository<OwnershipNode> nodes, PerimeterViews views, GroupJournalViews journalViews, PerimeterAuditor auditor, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateJournalCommand, JournalDto>
{
    /// <inheritdoc/>
    public Task<JournalDto> Handle(CreateJournalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JournalDto> HandleCoreAsync(CreateJournalCommand request, CancellationToken cancellationToken)
    {
        var perimeter = await views.RequireOpenAsync(request.PerimeterId, cancellationToken).ConfigureAwait(false);
        var inputs = request.Lines!;
        var known = (await nodes.ListAsync(n => n.PerimeterId == perimeter.Id, cancellationToken).ConfigureAwait(false)).Select(n => n.Id).ToHashSet();
        GroupJournalRules.Check(inputs, known);
        var journal = new EliminationJournal
        {
            PerimeterId = perimeter.Id,
            Number = await journalViews.NextAdjustmentNumberAsync(perimeter, cancellationToken).ConfigureAwait(false),
            Phase = "gaap_adjustment",
            Description = request.Description!.Trim(),
            Rationale = request.Rationale,
            IsAutomatic = false,
        };
        await journals.AddAsync(journal, cancellationToken).ConfigureAwait(false);
        List<EliminationJournalLine> added = [];
        foreach (var input in inputs)
        {
            var line = new EliminationJournalLine
            {
                PerimeterId = perimeter.Id,
                JournalId = journal.Id,
                LineNo = added.Count + 1,
                AccountCode = input.AccountCode!.Trim(),
                AccountName = await journalViews.AccountNameAsync(input.AccountCode.Trim(), cancellationToken).ConfigureAwait(false),
                NodeId = input.NodeId,
                Debit = GroupMath.Round(input.Debit ?? 0m),
                Credit = GroupMath.Round(input.Credit ?? 0m),
                Formula = "manual",
                SourceRef = "manual",
            };
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            added.Add(line);
        }

        await auditor.RecordAsync(perimeter.Id, "journal_posted", new { journal = journal.Number }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return journalViews.Present(journal, added, includeLines: true);
    }
}
