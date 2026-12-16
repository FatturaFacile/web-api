// <copyright file="ListAccountMappingsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FxHedging.AccountMappings;

/// <summary>Handles <see cref="ListAccountMappingsQuery"/>.</summary>
/// <param name="reader">The mapping reader.</param>
public sealed class ListAccountMappingsQueryHandler(AccountMappingReader reader) : IRequestHandler<ListAccountMappingsQuery, IReadOnlyList<AccountMappingDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AccountMappingDto>> Handle(ListAccountMappingsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.OverviewAsync(cancellationToken);
    }
}
