// <copyright file="ListAccountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Handles <see cref="ListAccountsQuery"/>.
/// </summary>
/// <param name="accounts">The mailboxes.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAccountsQueryHandler(
    IRepository<CertifiedMailAccount> accounts,
    IMapper mapper)
    : IRequestHandler<ListAccountsQuery, IReadOnlyList<AccountDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AccountDto>> Handle(ListAccountsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<AccountDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await accounts.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return rows.OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase).Select(mapper.Map<AccountDto>).ToList();
    }
}
