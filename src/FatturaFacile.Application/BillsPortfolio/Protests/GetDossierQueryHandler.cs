// <copyright file="GetDossierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Protests;

/// <summary>Handles <see cref="GetDossierQuery"/>.</summary>
/// <param name="reader">The case reader.</param>
public sealed class GetDossierQueryHandler(DossierReader reader) : IRequestHandler<GetDossierQuery, DossierDto>
{
    /// <inheritdoc/>
    public Task<DossierDto> Handle(GetDossierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return reader.DetailAsync(request.Id, cancellationToken);
    }
}
