// <copyright file="ListAccountDefaultsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.AccountDefaults;

/// <summary>Handles <see cref="ListAccountDefaultsQuery"/>.</summary>
/// <param name="reader">The account reader.</param>
public sealed class ListAccountDefaultsQueryHandler(AccountDefaultReader reader) : IRequestHandler<ListAccountDefaultsQuery, IReadOnlyList<AccountDefaultDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AccountDefaultDto>> Handle(ListAccountDefaultsQuery request, CancellationToken cancellationToken) =>
        reader.AllAsync(cancellationToken);
}
