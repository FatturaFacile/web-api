// <copyright file="GetFundBalancesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Funds;

/// <summary>Handles <see cref="GetFundBalancesQuery"/>.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="ledger">The fund ledger.</param>
public sealed class GetFundBalancesQueryHandler(AssociationCapabilityGate gate, FundLedger ledger)
    : IRequestHandler<GetFundBalancesQuery, FundBalancesDto>
{
    /// <inheritdoc/>
    public Task<FundBalancesDto> Handle(GetFundBalancesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FundBalancesDto> HandleCoreAsync(GetFundBalancesQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        DateOnly? until = request.Year is { } year ? new DateOnly(year, 12, 31) : null;
        return await ledger.BalancesAsync(until, cancellationToken).ConfigureAwait(false);
    }
}
