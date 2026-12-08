// <copyright file="RecordItalianVatF24PaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.F24;

/// <summary>
/// Handles <see cref="RecordItalianVatF24PaymentCommand"/>.
/// </summary>
/// <param name="payments">The payments.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordItalianVatF24PaymentCommandHandler(IRepository<ItalianVatF24Payment> payments, IUnitOfWork unitOfWork)
    : IRequestHandler<RecordItalianVatF24PaymentCommand, ItalianVatF24Dto>
{
    /// <inheritdoc />
    public Task<ItalianVatF24Dto> Handle(RecordItalianVatF24PaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatF24Dto> HandleCoreAsync(RecordItalianVatF24PaymentCommand command, CancellationToken cancellationToken)
    {
        var found = await payments.ListAsync(p => p.Id == command.Id, cancellationToken).ConfigureAwait(false);
        var payment = found.Count > 0 ? found[0] : throw ItalianVatCuRefusals.F24Missing();
        payment.RecordPayment(command.Amount!.Value, DateOnly.FromDateTime(command.PaidAt!.Value), command.Reference);
        payments.Update(payment);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return ItalianVatF24Dto.From(payment);
    }
}
