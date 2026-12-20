// <copyright file="FindArubaRemoteInvoicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Handles <see cref="FindArubaRemoteInvoicesQuery"/>.</summary>
/// <param name="gateway">The Aruba gateway.</param>
public sealed class FindArubaRemoteInvoicesQueryHandler(IArubaGateway gateway) : IRequestHandler<FindArubaRemoteInvoicesQuery, ArubaRemotePage>
{
    /// <inheritdoc/>
    public Task<ArubaRemotePage> Handle(FindArubaRemoteInvoicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return gateway.FindInvoicesAsync(request.Search, cancellationToken);
    }
}
