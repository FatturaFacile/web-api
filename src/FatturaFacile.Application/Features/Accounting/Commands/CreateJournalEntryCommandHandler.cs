// <copyright file="CreateJournalEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.DTOs;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Features.Accounting.Commands;

/// <summary>
/// Handler for <see cref="CreateJournalEntryCommand"/>: books the entry in the module journal, draft or posted, in the fiscal period
/// of its date (the fiscal year is opened when the desktop has none yet).
/// </summary>
/// <param name="journal">The desktop prima nota on the module journal.</param>
/// <param name="accounts">The ledger account repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateJournalEntryCommandHandler(DesktopJournal journal, IRepository<LedgerAccount> accounts, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateJournalEntryCommand, GeneralLedgerEntryDto>
{
    /// <inheritdoc/>
    public Task<GeneralLedgerEntryDto> Handle(CreateJournalEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return HandleInternalAsync(request, cancellationToken);
    }

    private async Task<GeneralLedgerEntryDto> HandleInternalAsync(CreateJournalEntryCommand request, CancellationToken cancellationToken)
    {
        var accountIds = request.Lines.Select(static l => l.AccountId).Distinct().ToList();
        var known = await accounts.ListAsync(a => accountIds.Contains(a.Id), cancellationToken).ConfigureAwait(false);
        if (known.Count != accountIds.Count)
        {
            throw new JournalValidationException(JournalViolation.MissingAccount);
        }

        var created = await journal.CreateAsync(
            new DesktopJournalRequest(
                request.PostingDate.Date,
                request.Description.Trim(),
                request.LedgerType,
                request.Lines,
                request.PostImmediately,
                request.SourceDocumentType),
            cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return created;
    }
}
