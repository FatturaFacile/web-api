// <copyright file="ListCommercialDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="ListCommercialDocumentsQuery"/>.</summary>
/// <param name="documents">The documents.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListCommercialDocumentsQueryHandler(
    IRepository<CommercialDocument> documents,
    IGridQuery gridQuery,
    IMapper mapper) : IRequestHandler<ListCommercialDocumentsQuery, GridResult<CommercialDocumentDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<CommercialDocumentDto>> Handle(ListCommercialDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<CommercialDocumentDto>> HandleCoreAsync(ListCommercialDocumentsQuery request, CancellationToken cancellationToken)
    {
        var source = documents.Query();
        if (request.DocumentType is { } type)
        {
            source = source.Where(d => d.DocumentType == type);
        }

        if (request.GatewayStatus is { } status)
        {
            source = source.Where(d => d.GatewayStatus == status);
        }

        if (request.From is { } from)
        {
            source = source.Where(d => d.IssueDate >= from);
        }

        if (request.To is { } to)
        {
            source = source.Where(d => d.IssueDate <= to);
        }

        var ordered = source.OrderByDescending(d => d.FiscalYear).ThenByDescending(d => d.SequentialNumber);
        var result = await gridQuery.ExecuteAsync(ordered, CommercialDocumentListings.Documents, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(mapper.Map<CommercialDocumentDto>);
    }
}
