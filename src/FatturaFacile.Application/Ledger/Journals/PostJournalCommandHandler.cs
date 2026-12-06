// <copyright file="PostJournalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="PostJournalCommand"/>.
/// </summary>
/// <param name="manual">The manual journal service.</param>
public sealed class PostJournalCommandHandler(ManualJournalService manual) : IRequestHandler<PostJournalCommand, JournalDto>
{
    /// <inheritdoc/>
    public Task<JournalDto> Handle(PostJournalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JournalDto> HandleCoreAsync(PostJournalCommand command, CancellationToken cancellationToken) =>
        JournalDto.From(await manual.PostDraftAsync(command.Id, cancellationToken).ConfigureAwait(false));
}
