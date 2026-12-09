// <copyright file="ReverseJournalEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.DTOs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Features.Accounting.Commands;

/// <summary>
/// Handler for <see cref="ReverseJournalEntryCommand"/>: reverses the posted entry of the module journal with a linked counter-entry.
/// </summary>
/// <param name="journal">The desktop prima nota on the module journal.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReverseJournalEntryCommandHandler(DesktopJournal journal, IUnitOfWork unitOfWork) : IRequestHandler<ReverseJournalEntryCommand, GeneralLedgerEntryDto>
{
    /// <inheritdoc/>
    public Task<GeneralLedgerEntryDto> Handle(ReverseJournalEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return HandleInternalAsync(request, cancellationToken);
    }

    private async Task<GeneralLedgerEntryDto> HandleInternalAsync(ReverseJournalEntryCommand request, CancellationToken cancellationToken)
    {
        var reversal = await journal.ReverseAsync(request.EntryId, request.ReversalDate, request.Reason, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return reversal;
    }
}
