// <copyright file="CreateJournalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="CreateJournalCommand"/>.
/// </summary>
/// <param name="manual">The manual journal service.</param>
/// <param name="periods">The fiscal period resolver.</param>
public sealed class CreateJournalCommandHandler(ManualJournalService manual, FiscalPeriodResolver periods) : IRequestHandler<CreateJournalCommand, JournalDto>
{
    /// <inheritdoc/>
    public Task<JournalDto> Handle(CreateJournalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JournalDto> HandleCoreAsync(CreateJournalCommand command, CancellationToken cancellationToken)
    {
        var postingDate = command.PostingDate!.Value;
        var periodId = command.FiscalPeriodId ?? (await periods.ForDateAsync(postingDate, cancellationToken).ConfigureAwait(false)).Id;
        var journal = new JournalPostingRequest
        {
            FiscalPeriodId = periodId,
            PostingDate = postingDate,
            DocumentDate = command.DocumentDate,
            AutoReverseOn = command.AutoReverseOn,
            LedgerType = command.LedgerType ?? JournalTypes.StatutoryLedger,
            JournalType = command.JournalType ?? JournalTypes.Standard,
            Description = command.Description,
            SourceDocumentType = command.SourceDocumentType,
            SourceDocumentId = command.SourceDocumentId,
            BatchId = command.BatchId,
            Status = command.Status ?? JournalStatuses.Posted,
            Lines = [.. command.Lines!.Select(l => l.ToPostingLine())],
        };
        var posted = await manual.CreateAsync(new ManualJournalRequest(journal, command.PostToLedgers ?? []), cancellationToken).ConfigureAwait(false);
        return JournalDto.From(posted);
    }
}
