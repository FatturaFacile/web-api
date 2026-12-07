// <copyright file="ListUs1099RecipientsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Handles <see cref="ListUs1099RecipientsQuery"/>: needs accounting access (Laravel policy "viewRegisters").
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="recipients">The recipient repository.</param>
public sealed class ListUs1099RecipientsQueryHandler(LedgerAccountingAccess access, IRepository<Us1099Recipient> recipients)
    : IRequestHandler<ListUs1099RecipientsQuery, IReadOnlyList<Us1099RecipientDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<Us1099RecipientDto>> Handle(ListUs1099RecipientsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<Us1099RecipientDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var rows = await recipients.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase).ThenBy(r => r.Id).Select(Us1099RecipientDto.From)];
    }
}
