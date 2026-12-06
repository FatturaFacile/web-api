// <copyright file="UnletterCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Letterings;

/// <summary>
/// Handles <see cref="UnletterCommand"/>: the accounting access is checked first (Laravel policy "manageSettings").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="service">The lettering service.</param>
public sealed class UnletterCommandHandler(LedgerAccountingAccess access, JournalLetteringService service) : IRequestHandler<UnletterCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(UnletterCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(UnletterCommand command, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var released = await service.UnletterAsync(command.Code, cancellationToken).ConfigureAwait(false);
        return released > 0 ? true : throw LetteringErrors.Missing();
    }
}
