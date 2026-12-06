// <copyright file="SubmitJournalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="SubmitJournalCommand"/>.
/// </summary>
/// <param name="manual">The manual journal service.</param>
public sealed class SubmitJournalCommandHandler(ManualJournalService manual) : IRequestHandler<SubmitJournalCommand, JournalDto>
{
    /// <inheritdoc/>
    public Task<JournalDto> Handle(SubmitJournalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JournalDto> HandleCoreAsync(SubmitJournalCommand command, CancellationToken cancellationToken) =>
        JournalDto.From(await manual.SubmitAsync(command.Id, cancellationToken).ConfigureAwait(false));
}
