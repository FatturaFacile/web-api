// <copyright file="GetOaiEreportQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiEreportQuery"/>.</summary>
/// <param name="rows">The reports.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetOaiEreportQueryHandler(OaiEreports rows, IMapper mapper)
    : IRequestHandler<GetOaiEreportQuery, OaiEreportDto>
{
    /// <inheritdoc/>
    public Task<OaiEreportDto> Handle(GetOaiEreportQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiEreportDto> HandleCoreAsync(GetOaiEreportQuery request, CancellationToken cancellationToken)
        => mapper.Map<OaiEreportDto>(await rows.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
