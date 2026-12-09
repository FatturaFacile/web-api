// <copyright file="PostJournalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Missions;
using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="PostJournalCommand"/> and offers the posting to the Academy.
/// </summary>
/// <param name="manual">The manual journal service.</param>
/// <param name="academy">The Academy ERP event publisher.</param>
public sealed class PostJournalCommandHandler(ManualJournalService manual, IAcademyErpEventPublisher academy) : IRequestHandler<PostJournalCommand, JournalDto>
{
    /// <inheritdoc/>
    public Task<JournalDto> Handle(PostJournalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JournalDto> HandleCoreAsync(PostJournalCommand command, CancellationToken cancellationToken)
    {
        var journal = JournalDto.From(await manual.PostDraftAsync(command.Id, cancellationToken).ConfigureAwait(false));
        await academy.PublishAsync(
            AcademyErpEvents.JournalPosted,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["journal_id"] = journal.Id },
            cancellationToken).ConfigureAwait(false);
        return journal;
    }
}
