// <copyright file="GetOaiCashierQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Handles <see cref="GetOaiCashierQuery"/>.</summary>
/// <param name="cashiers">The cashiers.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetOaiCashierQueryHandler(OaiCashiers cashiers, IMapper mapper) : IRequestHandler<GetOaiCashierQuery, OaiCashierDto>
{
    /// <inheritdoc/>
    public Task<OaiCashierDto> Handle(GetOaiCashierQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OaiCashierDto> HandleCoreAsync(GetOaiCashierQuery request, CancellationToken cancellationToken) =>
        mapper.Map<OaiCashierDto>(await cashiers.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false));
}
