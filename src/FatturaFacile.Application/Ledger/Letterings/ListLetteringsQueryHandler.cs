// <copyright file="ListLetteringsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Letterings;

/// <summary>
/// Handles <see cref="ListLetteringsQuery"/>: the accounting access is checked first (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="service">The lettering service.</param>
public sealed class ListLetteringsQueryHandler(LedgerAccountingAccess access, JournalLetteringService service)
    : IRequestHandler<ListLetteringsQuery, IReadOnlyList<LetteringDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<LetteringDto>> Handle(ListLetteringsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<LetteringDto>> HandleCoreAsync(ListLetteringsQuery request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        return await service.ListAsync(request.AccountId, cancellationToken).ConfigureAwait(false);
    }
}
