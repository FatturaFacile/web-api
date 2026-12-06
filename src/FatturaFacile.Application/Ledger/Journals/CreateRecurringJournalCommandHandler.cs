// <copyright file="CreateRecurringJournalCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Journals;

/// <summary>
/// Handles <see cref="CreateRecurringJournalCommand"/>.
/// </summary>
/// <param name="recurring">The recurring journal service.</param>
public sealed class CreateRecurringJournalCommandHandler(RecurringJournalService recurring) : IRequestHandler<CreateRecurringJournalCommand, RecurringJournalDto>
{
    /// <inheritdoc/>
    public Task<RecurringJournalDto> Handle(CreateRecurringJournalCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecurringJournalDto> HandleCoreAsync(CreateRecurringJournalCommand command, CancellationToken cancellationToken)
    {
        var draft = new RecurringJournalDraft(
            command.Name!,
            command.Description!,
            command.Frequency!,
            command.StartDate!.Value,
            command.EndDate,
            command.ReverseNextDay ?? false,
            [.. command.Lines!.Select(l => l.ToPostingLine())]);
        return RecurringJournalDto.From(await recurring.CreateAsync(draft, cancellationToken).ConfigureAwait(false));
    }
}
