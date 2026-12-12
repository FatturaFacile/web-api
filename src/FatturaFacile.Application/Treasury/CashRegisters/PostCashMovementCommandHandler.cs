// <copyright file="PostCashMovementCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.CashRegisters;

/// <summary>
/// Handles <see cref="PostCashMovementCommand"/>.
/// </summary>
/// <param name="booker">The cash register booker.</param>
public sealed class PostCashMovementCommandHandler(CashRegisterBooker booker) : IRequestHandler<PostCashMovementCommand, CashMovementResult>
{
    /// <inheritdoc/>
    public Task<CashMovementResult> Handle(PostCashMovementCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return booker.RecordAsync(
            new CashMovementRequest(
                request.CashRegisterId,
                request.MovementDate.Value!.Value,
                request.Direction.Value!,
                request.PaymentMethod.Value ?? CashPaymentMethods.Cash,
                request.Amount.Value!.Value,
                request.CounterAccountId.Value!.Value,
                request.Description.Value!,
                request.Reference.Value,
                request.IdempotencyKey.Value!),
            cancellationToken);
    }
}
