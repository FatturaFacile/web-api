// <copyright file="GetCommercialDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Handles <see cref="GetCommercialDocumentQuery"/>.</summary>
/// <param name="presenter">The presenter.</param>
public sealed class GetCommercialDocumentQueryHandler(
    CommercialDocumentPresenter presenter) : IRequestHandler<GetCommercialDocumentQuery, CommercialDocumentDto>
{
    /// <inheritdoc/>
    public Task<CommercialDocumentDto> Handle(GetCommercialDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return presenter.GetAsync(request.Id, cancellationToken);
    }
}
