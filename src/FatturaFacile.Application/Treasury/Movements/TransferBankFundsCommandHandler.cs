// <copyright file="TransferBankFundsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using MediatR;

namespace FatturaFacile.Application.Treasury.Movements;

/// <summary>
/// Handles <see cref="TransferBankFundsCommand"/>.
/// </summary>
/// <param name="poster">The treasury poster.</param>
public sealed class TransferBankFundsCommandHandler(TreasuryMovementPoster poster) : IRequestHandler<TransferBankFundsCommand, TreasuryMovementResult>
{
    /// <inheritdoc/>
    public Task<TreasuryMovementResult> Handle(TransferBankFundsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return poster.TransferAsync(
            new TreasuryTransfer(
                request.FromBankAccountId.Value!.Value,
                request.ToBankAccountId.Value!.Value,
                request.Amount.Value!.Value,
                request.TransferDate.Value!.Value,
                request.Description.Value,
                request.IdempotencyKey.Value!),
            cancellationToken);
    }
}
