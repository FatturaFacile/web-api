// <copyright file="PostJournalEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Accounting;
using FatturaFacile.Application.DTOs;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Features.Accounting.Commands;

/// <summary>
/// Handler for <see cref="PostJournalEntryCommand"/>: posts the draft entry of the module journal.
/// </summary>
/// <param name="journal">The desktop prima nota on the module journal.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PostJournalEntryCommandHandler(DesktopJournal journal, IUnitOfWork unitOfWork) : IRequestHandler<PostJournalEntryCommand, GeneralLedgerEntryDto>
{
    /// <inheritdoc/>
    public Task<GeneralLedgerEntryDto> Handle(PostJournalEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        return HandleInternalAsync(request, cancellationToken);
    }

    private async Task<GeneralLedgerEntryDto> HandleInternalAsync(PostJournalEntryCommand request, CancellationToken cancellationToken)
    {
        var posted = await journal.PostAsync(request.EntryId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        return posted;
    }
}
