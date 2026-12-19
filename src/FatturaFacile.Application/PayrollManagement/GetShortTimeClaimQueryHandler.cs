// <copyright file="GetShortTimeClaimQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Handles <see cref="GetShortTimeClaimQuery"/>.</summary>
/// <param name="claims">The finder and presenter of the cases and claims.</param>
public sealed class GetShortTimeClaimQueryHandler(ShortTimeClaims claims) : IRequestHandler<GetShortTimeClaimQuery, PayrollShortTimeClaimDto>
{
    /// <inheritdoc/>
    public Task<PayrollShortTimeClaimDto> Handle(GetShortTimeClaimQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollShortTimeClaimDto> HandleCoreAsync(GetShortTimeClaimQuery request, CancellationToken cancellationToken)
    {
        var claim = await claims.RequireClaimAsync(request.Id, cancellationToken).ConfigureAwait(false);
        return await claims.PresentAsync(claim, cancellationToken).ConfigureAwait(false);
    }
}
