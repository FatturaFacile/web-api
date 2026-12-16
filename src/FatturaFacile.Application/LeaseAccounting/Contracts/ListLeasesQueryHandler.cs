// <copyright file="ListLeasesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.LeaseAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>Handles <see cref="ListLeasesQuery"/>.</summary>
/// <param name="contracts">The leases.</param>
/// <param name="gridQuery">The grid.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListLeasesQueryHandler(IRepository<LeaseContract> contracts, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListLeasesQuery, GridResult<LeaseContractDto>>
{
    private static readonly GridColumnMap<LeaseContract> Columns = new GridColumnMap<LeaseContract>()
        .Add("number", c => c.Number)
        .Add("title", c => c.Title)
        .Add("lessor_name", c => c.LessorName)
        .Add("asset_class", c => c.AssetClass)
        .Add("accounting_standard", c => c.AccountingStandard)
        .Add("currency", c => c.Currency)
        .Add("commencement_date", c => c.CommencementDate)
        .Add("term_months", c => c.TermMonths)
        .Add("exemption", c => c.Exemption)
        .Add("status", c => c.Status);

    /// <inheritdoc/>
    public Task<GridResult<LeaseContractDto>> Handle(ListLeasesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    [SuppressMessage("Performance", "CA1862:Use the StringComparison method overloads", Justification = "StringComparison overloads cannot be translated to SQL.")]
    [SuppressMessage("Globalization", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL LOWER() by EF Core.")]
    private IQueryable<LeaseContract> Filtered(LeaseListFilter filter)
    {
        var selection = contracts.Query();
        if (!string.IsNullOrWhiteSpace(filter.Status))
        {
            selection = selection.Where(c => c.Status == filter.Status);
        }

        if (!string.IsNullOrWhiteSpace(filter.AssetClass))
        {
            selection = selection.Where(c => c.AssetClass == filter.AssetClass);
        }

        if (!string.IsNullOrWhiteSpace(filter.Currency))
        {
            selection = selection.Where(c => c.Currency == filter.Currency);
        }

        if (!string.IsNullOrWhiteSpace(filter.Exemption))
        {
            selection = selection.Where(c => c.Exemption == filter.Exemption);
        }

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim().ToLowerInvariant();
            selection = selection.Where(c => c.Number.ToLower().Contains(term) || c.Title.ToLower().Contains(term) || c.LessorName.ToLower().Contains(term));
        }

        return selection;
    }

    private async Task<GridResult<LeaseContractDto>> HandleCoreAsync(ListLeasesQuery request, CancellationToken cancellationToken)
    {
        var selection = Filtered(request.Filter).OrderByDescending(c => c.CommencementDate).ThenByDescending(c => c.Number);
        var result = await gridQuery.ExecuteAsync(selection, Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<LeaseContractDto>);
    }
}
