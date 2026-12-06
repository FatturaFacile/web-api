// <copyright file="ListDeclarationsOfIntentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// Handles <see cref="ListDeclarationsOfIntentQuery"/>.
/// </summary>
/// <param name="declarations">The declaration repository.</param>
/// <param name="gridQuery">The grid engine.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListDeclarationsOfIntentQueryHandler(IRepository<DeclarationOfIntent> declarations, IGridQuery gridQuery, IMapper mapper)
    : IRequestHandler<ListDeclarationsOfIntentQuery, GridResult<DeclarationOfIntentDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<DeclarationOfIntentDto>> Handle(ListDeclarationsOfIntentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<GridResult<DeclarationOfIntentDto>> HandleCoreAsync(ListDeclarationsOfIntentQuery request, CancellationToken cancellationToken)
    {
        var query = declarations.Query();
        if (request.ContactId is { } contactId)
        {
            query = query.Where(d => d.ContactId == contactId);
        }

        if (!string.IsNullOrWhiteSpace(request.Direction))
        {
            var direction = request.Direction.Trim();
            query = query.Where(d => d.Direction == direction);
        }

        if (int.TryParse(request.Year, NumberStyles.Integer, CultureInfo.InvariantCulture, out var year))
        {
            query = query.Where(d => d.Year == year);
        }

        return gridQuery.ExecuteAsync(
            query.OrderByDescending(d => d.ReceiptDate).ThenBy(d => d.ProtocolNumber).ThenBy(d => d.Id),
            DeclarationOfIntentListing.Columns,
            request.Grid,
            rows => rows.ProjectTo<DeclarationOfIntentDto>(mapper.ConfigurationProvider),
            cancellationToken);
    }
}
