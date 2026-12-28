// <copyright file="ListRecycleBinTypesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Platform.RecycleBin;

/// <summary>Handles <see cref="ListRecycleBinTypesQuery"/>.</summary>
/// <param name="store">The deleted records.</param>
public sealed class ListRecycleBinTypesQueryHandler(IRecycleBinStore store) : IRequestHandler<ListRecycleBinTypesQuery, IReadOnlyList<RecycleBinTypeDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<RecycleBinTypeDto>> Handle(ListRecycleBinTypesQuery request, CancellationToken cancellationToken)
    {
        var types = new List<RecycleBinTypeDto>();
        foreach (var type in RecycleBinCatalog.Types)
        {
            var count = await store.CountAsync(type, cancellationToken).ConfigureAwait(false);
            types.Add(new RecycleBinTypeDto(type, count, RecycleBinCatalog.IsPurgeable(type)));
        }

        return types;
    }
}
