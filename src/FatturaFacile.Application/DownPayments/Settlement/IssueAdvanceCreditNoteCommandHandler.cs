// <copyright file="IssueAdvanceCreditNoteCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Settlement;

/// <summary>
/// Handles <see cref="IssueAdvanceCreditNoteCommand"/> (Laravel "AdvanceCreditNoteService::issue").
/// </summary>
/// <param name="loader">The loader of the records of the chain.</param>
/// <param name="creditNotes">The credit notes of the advances.</param>
/// <param name="reader">The reader of the graph.</param>
public sealed class IssueAdvanceCreditNoteCommandHandler(ChainLoader loader, AdvanceCreditNoter creditNotes, ChainReader reader)
    : IRequestHandler<IssueAdvanceCreditNoteCommand, CreditNoteResultDto>
{
    /// <inheritdoc/>
    public Task<CreditNoteResultDto> Handle(IssueAdvanceCreditNoteCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CreditNoteResultDto> HandleCoreAsync(IssueAdvanceCreditNoteCommand command, CancellationToken cancellationToken)
    {
        var chain = await loader.ChainAsync(command.ChainId, cancellationToken).ConfigureAwait(false);
        var link = await loader.LinkAsync(chain, command.LinkId, cancellationToken).ConfigureAwait(false);
        var credit = await creditNotes.IssueAsync(chain, link, command.Credit.ToRequest(), cancellationToken).ConfigureAwait(false);
        return new CreditNoteResultDto(credit.DocumentId, credit.DocumentNumber, await reader.DetailAsync(chain, cancellationToken).ConfigureAwait(false));
    }
}
