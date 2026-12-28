// <copyright file="InitiateTerminalPaymentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="InitiateTerminalPaymentCommand"/>: the payment is recorded first, then handed to the terminal.</summary>
/// <param name="devices">The devices.</param>
/// <param name="orders">The till orders.</param>
/// <param name="transactions">The payments.</param>
/// <param name="terminals">The terminal service.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InitiateTerminalPaymentCommandHandler(
    IRepository<FiscalPrinterDevice> devices,
    IRepository<PosOrder> orders,
    IRepository<PaymentTerminalTransaction> transactions,
    PaymentTerminalService terminals,
    IMapper mapper,
    IUnitOfWork unitOfWork) : IRequestHandler<InitiateTerminalPaymentCommand, PaymentTerminalTransactionDto>
{
    /// <inheritdoc/>
    public Task<PaymentTerminalTransactionDto> Handle(InitiateTerminalPaymentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentTerminalTransactionDto> HandleCoreAsync(InitiateTerminalPaymentCommand request, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(request.FiscalDeviceId!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw FiscalRule.Broken("fiscal_device_id", "device_not_found", "The selected device does not exist.");
        if (request.PosOrderId is { } order && !await orders.AnyAsync(o => o.Id == order, cancellationToken).ConfigureAwait(false))
        {
            throw FiscalRule.Broken("pos_order_id", "order_not_found", "The selected order does not exist.");
        }

        var transaction = new PaymentTerminalTransaction
        {
            PosOrderId = request.PosOrderId,
            FiscalDeviceId = device.Id,
            Provider = TerminalSetup.Required(TerminalSetup.Of(device).Provider),
            Amount = request.Amount!.Value,
            Currency = request.Currency?.ToUpperInvariant() ?? FiscalCountries.CurrencyOf(device.CountryCode),
            Status = TerminalTransactionStatuses.Initiated,
        };
        await transactions.AddAsync(transaction, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        // From here the terminal may act: a client that gives up must not leave the outcome unrecorded.
        await terminals.InitiateAsync(transaction, device, CancellationToken.None).ConfigureAwait(false);
        return mapper.Map<PaymentTerminalTransactionDto>(transaction);
    }
}
