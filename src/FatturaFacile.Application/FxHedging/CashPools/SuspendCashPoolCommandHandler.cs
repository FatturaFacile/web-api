// <copyright file="SuspendCashPoolCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using MediatR;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Handles <see cref="SuspendCashPoolCommand"/>.</summary>
/// <param name="writer">The status writer.</param>
public sealed class SuspendCashPoolCommandHandler(CashPoolStatusWriter writer) : IRequestHandler<SuspendCashPoolCommand, CashPoolDto>
{
    /// <inheritdoc/>
    public Task<CashPoolDto> Handle(SuspendCashPoolCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return writer.SetAsync(request.Id, FxPoolStatuses.Suspended, cancellationToken);
    }
}
