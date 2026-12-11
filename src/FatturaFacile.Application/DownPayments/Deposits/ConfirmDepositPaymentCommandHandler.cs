// <copyright file="ConfirmDepositPaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DownPayments.Common;
using MediatR;

namespace FatturaFacile.Application.DownPayments.Deposits;

/// <summary>
/// Handles <see cref="ConfirmDepositPaymentCommand"/> (Laravel "DepositService::confirmPayment").
/// </summary>
/// <param name="loader">The loader of the records of the chain.</param>
/// <param name="deposits">The deposits.</param>
public sealed class ConfirmDepositPaymentCommandHandler(ChainLoader loader, DepositService deposits)
    : IRequestHandler<ConfirmDepositPaymentCommand, DepositDto>
{
    /// <inheritdoc/>
    public Task<DepositDto> Handle(ConfirmDepositPaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DepositDto> HandleCoreAsync(ConfirmDepositPaymentCommand command, CancellationToken cancellationToken)
    {
        var chain = await loader.ChainAsync(command.ChainId, cancellationToken).ConfigureAwait(false);
        var deposit = await loader.DepositAsync(chain, command.DepositId, cancellationToken).ConfigureAwait(false);
        var confirmed = await deposits.ConfirmPaymentAsync(chain, deposit, command.PaidAt.Value!.Value, command.PaymentAccount.Value, cancellationToken).ConfigureAwait(false);
        return DepositDto.From(confirmed);
    }
}
