// <copyright file="GetIntrastatPeriodicityQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Handles <see cref="GetIntrastatPeriodicityQuery"/>.</summary>
/// <param name="advisor">The advisor.</param>
public sealed class GetIntrastatPeriodicityQueryHandler(IntrastatPeriodicityAdvisor advisor)
    : IRequestHandler<GetIntrastatPeriodicityQuery, IntrastatPeriodicityAdviceDto>
{
    /// <inheritdoc/>
    public Task<IntrastatPeriodicityAdviceDto> Handle(GetIntrastatPeriodicityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return advisor.AdviseAsync(request.Year ?? 0, request.Quarter ?? 1, cancellationToken);
    }
}
