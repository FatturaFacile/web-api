// <copyright file="ListDataSourcesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Lists the datasets whose module the user can read.</summary>
/// <param name="sources">The sources.</param>
/// <param name="access">The access.</param>
public sealed class ListDataSourcesQueryHandler(PlatformDataSources sources, PlatformScaleAccess access)
    : IRequestHandler<ListDataSourcesQuery, DataSourcesDto>
{
    /// <inheritdoc/>
    public Task<DataSourcesDto> Handle(ListDataSourcesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<DataSourcesDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var items = new List<DataSourceDto>();
        foreach (var source in sources.All)
        {
            if (await access.AllowsAsync(source.Module, ModuleAccessLevel.Read, cancellationToken).ConfigureAwait(false))
            {
                items.Add(new DataSourceDto(source.Key, source.Columns, source.Sortable, source.Filterable, source.Searchable));
            }
        }

        return new DataSourcesDto(items, PlatformRowWriter.Formats);
    }
}
