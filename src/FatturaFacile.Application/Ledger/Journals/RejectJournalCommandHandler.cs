// <copyright file="RejectJournalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="RejectJournalCommand"/>.
/// </summary>
/// <param name="manual">The manual journal service.</param>
public sealed class RejectJournalCommandHandler(ManualJournalService manual) : IRequestHandler<RejectJournalCommand, JournalDto>
{
    /// <inheritdoc/>
    public Task<JournalDto> Handle(RejectJournalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JournalDto> HandleCoreAsync(RejectJournalCommand command, CancellationToken cancellationToken) =>
        JournalDto.From(await manual.RejectAsync(command.Id, command.Reason!, cancellationToken).ConfigureAwait(false));
}
