// <copyright file="CloseCashPoolCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using MediatR;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>Handles <see cref="CloseCashPoolCommand"/>.</summary>
/// <param name="writer">The status writer.</param>
public sealed class CloseCashPoolCommandHandler(CashPoolStatusWriter writer) : IRequestHandler<CloseCashPoolCommand, CashPoolDto>
{
    /// <inheritdoc/>
    public Task<CashPoolDto> Handle(CloseCashPoolCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return writer.SetAsync(request.Id, FxPoolStatuses.Closed, cancellationToken);
    }
}
