// <copyright file="RefreshTerminalPaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="RefreshTerminalPaymentCommand"/>.</summary>
/// <param name="transactions">The payments.</param>
/// <param name="devices">The devices.</param>
/// <param name="terminals">The terminal service.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RefreshTerminalPaymentCommandHandler(
    IRepository<PaymentTerminalTransaction> transactions,
    IRepository<FiscalPrinterDevice> devices,
    PaymentTerminalService terminals,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<RefreshTerminalPaymentCommand, PaymentTerminalTransactionDto>
{
    /// <inheritdoc/>
    public Task<PaymentTerminalTransactionDto> Handle(RefreshTerminalPaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<PaymentTerminalTransactionDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var transaction = await LoadAsync(id, cancellationToken).ConfigureAwait(false);
        var device = await devices.GetByIdAsync(transaction.FiscalDeviceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalPrinterDevice), transaction.FiscalDeviceId);
        try
        {
            await terminals.RefreshAsync(transaction, device, cancellationToken).ConfigureAwait(false);
        }
        catch (ConflictException)
        {
            // The callback completed the payment in the meantime: its result stands.
            unitOfWork.DiscardChanges();
            transaction = await LoadAsync(id, cancellationToken).ConfigureAwait(false);
        }

        return mapper.Map<PaymentTerminalTransactionDto>(transaction);
    }

    private async Task<PaymentTerminalTransaction> LoadAsync(Guid id, CancellationToken cancellationToken) =>
        await transactions.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(PaymentTerminalTransaction), id);
}
