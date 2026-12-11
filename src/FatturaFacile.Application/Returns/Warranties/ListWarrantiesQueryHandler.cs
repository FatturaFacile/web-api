// <copyright file="ListWarrantiesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Linq.Expressions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Warranties;

/// <summary>
/// Handles <see cref="ListWarrantiesQuery"/> (Laravel "WarrantyController::index"): warranties by end date.
/// </summary>
/// <param name="warranties">The warranties.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="assembler">The view builder.</param>
public sealed class ListWarrantiesQueryHandler(IRepository<Warranty> warranties, IGridQuery gridQuery, WarrantyAssembler assembler)
    : IRequestHandler<ListWarrantiesQuery, GridResult<WarrantyDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<WarrantyDto>> Handle(ListWarrantiesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    private static Expression<Func<Warranty, bool>> Searching(string needle) => w =>
        (w.SerialNumber != null && w.SerialNumber.ToLower().Contains(needle)) || (w.LotNumber != null && w.LotNumber.ToLower().Contains(needle));

    private IQueryable<Warranty> Narrow(ListWarrantiesQuery request)
    {
        var source = warranties.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            source = source.Where(w => w.Status == status);
        }

        if (Guid.TryParse(request.ProductId, out var product))
        {
            source = source.Where(w => w.ProductId == product);
        }

        if (Guid.TryParse(request.ContactId, out var contact))
        {
            source = source.Where(w => w.ContactId == contact);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            source = source.Where(Searching(request.Search.Trim().ToLowerInvariant()));
        }

        var today = assembler.Today();
        if (int.TryParse(request.Expiring, NumberStyles.None, CultureInfo.InvariantCulture, out var days) && days > 0)
        {
            var until = today.AddDays(days);
            source = source.Where(w => w.Status == WarrantyStatuses.Active && w.EndsOn >= today && w.EndsOn <= until);
        }

        return ListWarrantiesQueryValidator.IsTruthy(request.Expired)
            ? source.Where(w => w.Status == WarrantyStatuses.Active && w.EndsOn < today)
            : source;
    }

    private async Task<GridResult<WarrantyDto>> HandleCoreAsync(ListWarrantiesQuery request, CancellationToken cancellationToken)
    {
        var ordered = Narrow(request).OrderBy(w => w.EndsOn).ThenBy(w => w.SerialNumber).ThenBy(w => w.Id);
        var result = await gridQuery.ExecuteAsync(ordered, WarrantyGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<WarrantyDto>(values);
        }

        var page = result.Page!;
        var built = await assembler.BuildAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<WarrantyDto>([.. built], page.Total, page.CurrentPage, page.PerPage));
    }
}
