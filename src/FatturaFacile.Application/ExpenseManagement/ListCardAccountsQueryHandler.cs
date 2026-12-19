// <copyright file="ListCardAccountsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.ExpenseManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Handles <see cref="ListCardAccountsQuery"/>.</summary>
/// <param name="accounts">The cards.</param>
/// <param name="actors">The actors.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCardAccountsQueryHandler(IRepository<ExpenseCardAccount> accounts, ExpenseActors actors, IMapper mapper)
    : IRequestHandler<ListCardAccountsQuery, IReadOnlyList<ExpenseCardAccountDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<ExpenseCardAccountDto>> Handle(ListCardAccountsQuery request, CancellationToken cancellationToken)
    {
        await actors.EnsureCardViewerAsync(cancellationToken).ConfigureAwait(false);
        var rows = await accounts.ListAsync(a => a.IsActive, cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderBy(a => a.HolderName, StringComparer.OrdinalIgnoreCase).ThenBy(a => a.Id).Select(mapper.Map<ExpenseCardAccountDto>)];
    }
}
