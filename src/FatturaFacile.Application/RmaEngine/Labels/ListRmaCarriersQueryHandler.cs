// <copyright file="ListRmaCarriersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.RmaEngine.Labels;

/// <summary>
/// Handles <see cref="ListRmaCarriersQuery"/> (Laravel "RmaController@carriers").
/// </summary>
/// <param name="gateway">The shipping port.</param>
public sealed class ListRmaCarriersQueryHandler(IReturnLabelGateway gateway) : IRequestHandler<ListRmaCarriersQuery, IReadOnlyList<RmaCarrierDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<RmaCarrierDto>> Handle(ListRmaCarriersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        IReadOnlyList<RmaCarrierDto> carriers = [.. gateway.Carriers().Select(c => new RmaCarrierDto(c.Key, c.Value))];
        return Task.FromResult(carriers);
    }
}
