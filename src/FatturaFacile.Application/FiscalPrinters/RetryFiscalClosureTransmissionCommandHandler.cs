// <copyright file="RetryFiscalClosureTransmissionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// Handles <see cref="RetryFiscalClosureTransmissionCommand"/>: sends the closure again and completes the register entry and the ledger posting
/// a failed first attempt left out.
/// </summary>
/// <param name="closures">The closures.</param>
/// <param name="devices">The devices.</param>
/// <param name="transmitter">The transmitter.</param>
/// <param name="register">The corrispettivi register.</param>
/// <param name="completer">The steps after the commit.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RetryFiscalClosureTransmissionCommandHandler(
    IRepository<DailyCorrispettiviClosure> closures,
    IRepository<FiscalPrinterDevice> devices,
    FiscalClosureTransmitter transmitter,
    IFiscalCorrispettiviRegister register,
    FiscalClosureCompleter completer,
    FiscalClosurePresenter presenter,
    IUnitOfWork unitOfWork) : IRequestHandler<RetryFiscalClosureTransmissionCommand, FiscalClosureDto>
{
    /// <inheritdoc/>
    public Task<FiscalClosureDto> Handle(RetryFiscalClosureTransmissionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<FiscalClosureDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var closure = await closures.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(DailyCorrispettiviClosure), id);
        var device = await devices.GetByIdAsync(closure.FiscalDeviceId, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalPrinterDevice), closure.FiscalDeviceId);
        var retryable = string.Equals(closure.TransmissionStatus, FiscalTransmissionStatuses.Pending, StringComparison.Ordinal)
            || string.Equals(closure.TransmissionStatus, FiscalTransmissionStatuses.Rejected, StringComparison.Ordinal);
        if (!retryable || !string.Equals(device.CountryCode, "IT", StringComparison.Ordinal))
        {
            throw FiscalRule.Broken("closure", "closure_not_retryable", "This closure cannot be sent again.");
        }

        if (!transmitter.CanSend(device))
        {
            throw FiscalRule.Broken("closure", "ade_not_configured", "The device has no AdE cloud channel: the RT sends its closures itself.");
        }

        if (closure.CorrispettiviRegisterEntryId is null)
        {
            var rows = FiscalJson.Read<List<VatBreakdownRow>>(closure.TotalVatBreakdownJson) ?? [];
            closure.CorrispettiviRegisterEntryId = await register.RegisterAsync(closure, rows, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        var currency = FiscalCountries.CurrencyOf(device.CountryCode);
        await completer.TransmitAsync(id, device, cancellationToken).ConfigureAwait(false);
        await completer.PostAsync(id, currency, cancellationToken).ConfigureAwait(false);
        return await presenter.ByIdAsync(id, cancellationToken).ConfigureAwait(false);
    }
}
