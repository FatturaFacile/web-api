// <copyright file="ListDataQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using MediatR;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>Pages a dataset by offset, by offset without total, or by cursor.</summary>
/// <param name="sources">The sources.</param>
/// <param name="access">The access.</param>
public sealed class ListDataQueryHandler(PlatformDataSources sources, PlatformScaleAccess access)
    : IRequestHandler<ListDataQuery, DataPageDto>
{
    /// <inheritdoc/>
    public Task<DataPageDto> Handle(ListDataQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DataPageDto> HandleCoreAsync(ListDataQuery request, CancellationToken cancellationToken)
    {
        var source = sources.Get(request.Resource);
        await access.RequireAsync(source.Module, ModuleAccessLevel.Read, cancellationToken).ConfigureAwait(false);
        var perPage = request.PerPage ?? 25;
        var descending = !string.Equals(request.Direction, "asc", StringComparison.Ordinal);
        var meta = new Dictionary<string, object?>(StringComparer.Ordinal) { ["per_page"] = perPage };
        IReadOnlyList<object?[]> rows;
        if (request.Cursor is not null || string.Equals(request.Pagination, "cursor", StringComparison.Ordinal))
        {
            Guid? after = Guid.TryParse(request.Cursor, out var last) ? last : null;
            var found = await source.AfterAsync(request.Filter, after, descending, perPage + 1, cancellationToken).ConfigureAwait(false);
            var more = found.Count > perPage;
            rows = [.. found.Take(perPage).Select(r => r.Cells)];
            meta["pagination"] = "cursor";
            meta["next_cursor"] = more ? found[perPage - 1].Id.ToString("N") : null;
            meta["has_more"] = more;
        }
        else
        {
            var page = request.Page ?? 1;
            var skip = (int)Math.Min(int.MaxValue, (page - 1L) * perPage);
            var found = await source.PageAsync(request.Filter, request.Sort, descending, skip, perPage + 1, cancellationToken).ConfigureAwait(false);
            rows = [.. found.Take(perPage)];
            meta["current_page"] = page;
            meta["has_more"] = found.Count > perPage;
            if (request.Total == false)
            {
                meta["pagination"] = "simple";
            }
            else
            {
                var total = await source.CountAsync(request.Filter, cancellationToken).ConfigureAwait(false);
                meta["pagination"] = "offset";
                meta["total"] = total;
                meta["last_page"] = Math.Max(1, (total + perPage - 1) / perPage);
            }
        }

        var columns = source.Columns;
        return new DataPageDto(
            [.. rows.Select(r => (IReadOnlyDictionary<string, object?>)columns.Select((c, i) => (c, r[i])).ToDictionary(p => p.c, p => p.Item2, StringComparer.Ordinal))],
            meta);
    }
}
