// <copyright file="ListNumberingDocumentTypesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.NumberingSeries;

/// <summary>
/// Handles <see cref="ListNumberingDocumentTypesQuery"/> (Laravel "DocumentNumberingService::documentTypes").
/// </summary>
public sealed class ListNumberingDocumentTypesQueryHandler
    : IRequestHandler<ListNumberingDocumentTypesQuery, IReadOnlyList<NumberingSeriesDocumentTypeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<NumberingSeriesDocumentTypeDto>> Handle(ListNumberingDocumentTypesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        IReadOnlyList<NumberingSeriesDocumentTypeDto> types =
        [
            .. DocumentTypes.Numbered.Select(type => new NumberingSeriesDocumentTypeDto(type, DocumentTypes.DefaultPrefix(type))),
        ];
        return Task.FromResult(types);
    }
}
