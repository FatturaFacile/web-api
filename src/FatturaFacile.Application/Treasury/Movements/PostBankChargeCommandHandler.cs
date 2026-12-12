// <copyright file="PostBankChargeCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using MediatR;

namespace FatturaFacile.Application.Treasury.Movements;

/// <summary>
/// Handles <see cref="PostBankChargeCommand"/>.
/// </summary>
/// <param name="poster">The treasury poster.</param>
public sealed class PostBankChargeCommandHandler(TreasuryMovementPoster poster) : IRequestHandler<PostBankChargeCommand, TreasuryMovementResult>
{
    /// <inheritdoc/>
    public Task<TreasuryMovementResult> Handle(PostBankChargeCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return poster.ChargeAsync(
            new TreasuryCharge(
                request.BankAccountId,
                request.MovementType.Value!,
                request.Amount.Value!.Value,
                request.MovementDate.Value!.Value,
                request.Description.Value,
                request.IdempotencyKey.Value!),
            cancellationToken);
    }
}
