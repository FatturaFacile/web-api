// <copyright file="ApproveJournalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="ApproveJournalCommand"/>.
/// </summary>
/// <param name="manual">The manual journal service.</param>
public sealed class ApproveJournalCommandHandler(ManualJournalService manual) : IRequestHandler<ApproveJournalCommand, JournalDto>
{
    /// <inheritdoc/>
    public Task<JournalDto> Handle(ApproveJournalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JournalDto> HandleCoreAsync(ApproveJournalCommand command, CancellationToken cancellationToken) =>
        JournalDto.From(await manual.ApproveAsync(command.Id, cancellationToken).ConfigureAwait(false));
}
