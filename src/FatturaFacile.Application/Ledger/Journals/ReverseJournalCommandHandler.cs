// <copyright file="ReverseJournalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Closing;
using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="ReverseJournalCommand"/>.
/// </summary>
/// <param name="posting">The posting service.</param>
/// <param name="actor">The signed-in user.</param>
public sealed class ReverseJournalCommandHandler(JournalPostingService posting, ClosingActor actor) : IRequestHandler<ReverseJournalCommand, JournalDto>
{
    /// <inheritdoc/>
    public Task<JournalDto> Handle(ReverseJournalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JournalDto> HandleCoreAsync(ReverseJournalCommand command, CancellationToken cancellationToken) =>
        JournalDto.From(await posting.ReverseAsync(command.Id, command.ReversalDate!.Value, command.Reason, actor.Id, cancellationToken).ConfigureAwait(false));
}
