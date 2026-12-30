// <copyright file="CancelTerminalPaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="CancelTerminalPaymentCommand"/>.</summary>
/// <param name="transactions">The payments.</param>
/// <param name="devices">The devices.</param>
/// <param name="terminals">The terminal service.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CancelTerminalPaymentCommandHandler(
    IRepository<PaymentTerminalTransaction> transactions,
    IRepository<FiscalPrinterDevice> devices,
    PaymentTerminalService terminals,
    IMapper mapper) : IRequestHandler<CancelTerminalPaymentCommand, PaymentTerminalTransactionDto>
{
    /// <inheritdoc/>
    public Task<PaymentTerminalTransactionDto> Handle(CancelTerminalPaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PaymentTerminalTransactionDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var transaction = await transactions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(PaymentTerminalTransaction), id);
        var device = await devices.GetByIdAsync(transaction.FiscalDeviceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalPrinterDevice), transaction.FiscalDeviceId);
        await terminals.CancelAsync(transaction, device, cancellationToken).ConfigureAwait(false);
        return mapper.Map<PaymentTerminalTransactionDto>(transaction);
    }
}
