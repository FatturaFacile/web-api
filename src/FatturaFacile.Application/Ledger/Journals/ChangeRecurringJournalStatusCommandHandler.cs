// <copyright file="ChangeRecurringJournalStatusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="ChangeRecurringJournalStatusCommand"/>.
/// </summary>
/// <param name="recurring">The recurring journal service.</param>
public sealed class ChangeRecurringJournalStatusCommandHandler(RecurringJournalService recurring) : IRequestHandler<ChangeRecurringJournalStatusCommand, RecurringJournalDto>
{
    /// <inheritdoc/>
    public Task<RecurringJournalDto> Handle(ChangeRecurringJournalStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecurringJournalDto> HandleCoreAsync(ChangeRecurringJournalStatusCommand command, CancellationToken cancellationToken) =>
        RecurringJournalDto.From(await recurring.ChangeStatusAsync(command.Id, command.Status!, cancellationToken).ConfigureAwait(false));
}
