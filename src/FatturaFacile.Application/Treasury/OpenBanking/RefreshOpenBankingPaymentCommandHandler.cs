// <copyright file="RefreshOpenBankingPaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Handles <see cref="RefreshOpenBankingPaymentCommand"/>.</summary>
/// <param name="gateway">The provider.</param>
/// <param name="access">The consent access.</param>
/// <param name="payments">The payments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RefreshOpenBankingPaymentCommandHandler(
    IOpenBankingGateway gateway,
    OpenBankingAccess access,
    IRepository<OpenBankingPayment> payments,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RefreshOpenBankingPaymentCommand, OpenBankingPaymentDto>
{
    /// <inheritdoc/>
    public Task<OpenBankingPaymentDto> Handle(RefreshOpenBankingPaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<OpenBankingPaymentDto> HandleCoreAsync(RefreshOpenBankingPaymentCommand command, CancellationToken cancellationToken)
    {
        var payment = await payments.GetByIdAsync(command.PaymentId, cancellationToken).ConfigureAwait(false)
            ?? throw OpenBankingErrors.PaymentNotFound();
        var consent = await access.FindAsync(payment.ConsentId, cancellationToken).ConfigureAwait(false);
        payment.ChangeStatus(await gateway.PaymentStatusAsync(access.Reveal(consent), payment.ExternalPaymentId, cancellationToken).ConfigureAwait(false));
        payments.Update(payment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return OpenBankingPresenter.Present(payment);
    }
}
