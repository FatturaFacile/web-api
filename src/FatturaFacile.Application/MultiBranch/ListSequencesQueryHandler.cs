// <copyright file="ListSequencesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="ListSequencesQuery"/>.</summary>
/// <param name="sequences">The sequences.</param>
/// <param name="scope">The company and branch scope.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="views">The sequence views.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListSequencesQueryHandler(IRepository<SectionalDocumentSequence> sequences, ICompanyBranchProvider scope, IGridQuery gridQuery, SequenceViews views, IMapper mapper)
    : IRequestHandler<ListSequencesQuery, GridResult<SectionalSequenceDto>>
{
    private static readonly GridColumnMap<SectionalDocumentSequence> Columns = new GridColumnMap<SectionalDocumentSequence>()
        .Add("document_type", s => s.DocumentType)
        .Add("fiscal_year", s => s.FiscalYear)
        .Add("prefix_pattern", s => s.PrefixPattern)
        .Add("current_last_number", s => s.CurrentLastNumber)
        .Add("sdi_series_code", s => s.SdiSeriesCode);

    /// <inheritdoc/>
    public Task<GridResult<SectionalSequenceDto>> Handle(ListSequencesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<SectionalSequenceDto>> HandleCoreAsync(ListSequencesQuery request, CancellationToken cancellationToken)
    {
        var query = sequences.Query();
        if (scope.Branches.BranchIds is { } visible)
        {
            query = query.Where(s => visible.Contains(s.BranchId));
        }

        if (request.BranchId is { } branchId)
        {
            query = query.Where(s => s.BranchId == branchId);
        }

        if (request.DocumentType is { } type)
        {
            query = query.Where(s => s.DocumentType == type);
        }

        if (request.FiscalYear is { } year)
        {
            query = query.Where(s => s.FiscalYear == year);
        }

        var result = await gridQuery.ExecuteAsync(
            query.OrderByDescending(s => s.FiscalYear).ThenBy(s => s.BranchId).ThenBy(s => s.DocumentType),
            Columns,
            request.Grid,
            q => q.ProjectTo<SectionalSequenceDto>(mapper.ConfigurationProvider),
            cancellationToken).ConfigureAwait(false);
        if (result.Page is not { } page)
        {
            return result;
        }

        var items = await views.CompleteAsync(page.Items, cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<SectionalSequenceDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
