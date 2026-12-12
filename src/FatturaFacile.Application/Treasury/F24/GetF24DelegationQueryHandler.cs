// <copyright file="GetF24DelegationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Handles <see cref="GetF24DelegationQuery"/>.</summary>
/// <param name="store">The delegation reader.</param>
public sealed class GetF24DelegationQueryHandler(F24DelegationStore store) : IRequestHandler<GetF24DelegationQuery, F24DelegationDto>
{
    /// <inheritdoc/>
    public Task<F24DelegationDto> Handle(GetF24DelegationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<F24DelegationDto> HandleCoreAsync(GetF24DelegationQuery request, CancellationToken cancellationToken)
    {
        var delegation = await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return store.Present(delegation, await store.LinesAsync(delegation.Id, cancellationToken).ConfigureAwait(false));
    }
}
