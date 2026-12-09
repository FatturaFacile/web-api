// <copyright file="CreateGeneralLedgerEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.DTOs;
using FatturaFacile.Domain.Accounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Features.Accounting.Commands;

/// <summary>
/// Handler for <see cref="CreateGeneralLedgerEntryCommand"/>: stores the entry as a draft in the module journal.
/// </summary>
/// <param name="journal">The desktop prima nota on the module journal.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateGeneralLedgerEntryCommandHandler(DesktopJournal journal, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateGeneralLedgerEntryCommand, GeneralLedgerEntryDto>
{
    /// <inheritdoc/>
    public Task<GeneralLedgerEntryDto> Handle(CreateGeneralLedgerEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return HandleInternalAsync(request, cancellationToken);
    }

    private async Task<GeneralLedgerEntryDto> HandleInternalAsync(CreateGeneralLedgerEntryCommand request, CancellationToken cancellationToken)
    {
        var created = await journal.CreateAsync(
            new DesktopJournalRequest(
                request.PostingDate,
                request.Description,
                LedgerBook.Statutory,
                [.. request.Lines.Select(static l => new JournalLineInput(l.AccountId, l.Debit, l.Credit, l.Description, l.CostCenterId))],
                PostImmediately: false,
                request.SourceDocumentType ?? "manual")
            {
                DocumentDate = request.DocumentDate,
                EntryNumber = request.EntryNumber,
                ReferenceId = request.ReferenceId,
            },
            cancellationToken).ConfigureAwait(false);

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return created;
    }
}
