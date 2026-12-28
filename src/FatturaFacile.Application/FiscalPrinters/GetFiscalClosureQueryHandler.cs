// <copyright file="GetFiscalClosureQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="GetFiscalClosureQuery"/>.</summary>
/// <param name="presenter">The presenter.</param>
public sealed class GetFiscalClosureQueryHandler(FiscalClosurePresenter presenter) : IRequestHandler<GetFiscalClosureQuery, FiscalClosureDto>
{
    /// <inheritdoc/>
    public Task<FiscalClosureDto> Handle(GetFiscalClosureQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return presenter.ByIdAsync(request.Id, cancellationToken);
    }
}
