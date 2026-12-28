// <copyright file="ExecuteFiscalZClosureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// Handles <see cref="ExecuteFiscalZClosureCommand"/>. The device is called before the transaction, the transmission and the ledger after it,
/// so a failure of either never undoes a Z report the printer already made.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="closures">The closures.</param>
/// <param name="emissions">The documents.</param>
/// <param name="day">The open day.</param>
/// <param name="gateway">The device gateway.</param>
/// <param name="register">The corrispettivi register.</param>
/// <param name="completer">The steps after the commit.</param>
/// <param name="presenter">The presenter.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ExecuteFiscalZClosureCommandHandler(
    IRepository<FiscalPrinterDevice> devices,
    IRepository<DailyCorrispettiviClosure> closures,
    IRepository<FiscalReceiptEmission> emissions,
    FiscalOpenDay day,
    FiscalDeviceGateway gateway,
    IFiscalCorrispettiviRegister register,
    FiscalClosureCompleter completer,
    FiscalClosurePresenter presenter,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ExecuteFiscalZClosureCommand, FiscalClosureDto>
{
    private const int Attempts = 3;

    /// <inheritdoc/>
    public Task<FiscalClosureDto> Handle(ExecuteFiscalZClosureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalClosureDto> HandleCoreAsync(ExecuteFiscalZClosureCommand request, CancellationToken cancellationToken)
    {
        var device = await LoadDeviceAsync(request.DeviceId, cancellationToken).ConfigureAwait(false);
        var today = FiscalBusinessDay.Of(clock.UtcNow, device.CountryCode);
        var date = request.ClosureDate ?? today;
        if (date > today)
        {
            throw FiscalRule.Broken("closure_date", "closure_future_day", "The closure date cannot be in the future.");
        }

        await EnsureClosableAsync(device.Id, date, cancellationToken).ConfigureAwait(false);

        // Of two requests that loaded the same version only one gets past this save, so the printer is not asked twice.
        device.LastIssuedAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var reported = await AskDeviceAsync(device, date, cancellationToken).ConfigureAwait(false);

        // From here the printer may have closed the day: a client that gives up must not lose the record of it.
        var id = await RecordAsync(request.DeviceId, date, reported, CancellationToken.None).ConfigureAwait(false);
        await completer.TransmitAsync(id, await LoadDeviceAsync(request.DeviceId, CancellationToken.None).ConfigureAwait(false), CancellationToken.None).ConfigureAwait(false);
        await completer.PostAsync(id, FiscalCountries.CurrencyOf(device.CountryCode), CancellationToken.None).ConfigureAwait(false);
        return await presenter.ByIdAsync(id, CancellationToken.None).ConfigureAwait(false);
    }

    private async Task<FiscalPrinterDevice> LoadDeviceAsync(Guid id, CancellationToken cancellationToken) =>
        await devices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(FiscalPrinterDevice), id);

    private async Task EnsureClosableAsync(Guid deviceId, DateOnly date, CancellationToken cancellationToken)
    {
        if (await closures.AnyAsync(c => c.FiscalDeviceId == deviceId && c.ClosureDate == date, cancellationToken).ConfigureAwait(false))
        {
            throw FiscalRule.Broken("closure_date", "closure_exists", "A Z closure already exists for this day.", (nameof(date), date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture)));
        }

        if (await emissions.AnyAsync(e => e.FiscalDeviceId == deviceId && e.TransmissionStatus == FiscalTransmissionStatuses.Pending, cancellationToken).ConfigureAwait(false))
        {
            throw FiscalRule.Broken("fiscal_device_id", "closure_pending_emissions", "The device has receipts waiting for the local bridge: confirm them before the closure.");
        }
    }

    private async Task<ZReportTotals?> AskDeviceAsync(FiscalPrinterDevice device, DateOnly date, CancellationToken cancellationToken)
    {
        if (!string.Equals(gateway.Mode(device), FiscalDeviceGateway.Network, StringComparison.Ordinal))
        {
            return null;
        }

        var builder = gateway.Builder(device);
        try
        {
            var response = await gateway.ExchangeAsync(device, "closure", builder.BuildZClosure(device, date), cancellationToken).ConfigureAwait(false);
            return builder.ReportsZClosure ? builder.ParseZReport(response) : null;
        }
        catch (FiscalDeviceUnreachableException exception)
        {
            device.Status = FiscalDeviceStatuses.Offline;
            _ = await unitOfWork.SaveChangesAsync(CancellationToken.None).ConfigureAwait(false);
            throw exception.MayHaveReached
                ? FiscalRule.Broken("fiscal_device_id", "closure_outcome_unknown", "The printer may have closed the day. Check it before trying again.")
                : FiscalRule.Broken("fiscal_device_id", "device_unreachable", "The printer did not answer.", ("message", exception.Message));
        }
    }

    private async Task<Guid> RecordAsync(Guid deviceId, DateOnly date, ZReportTotals? reported, CancellationToken cancellationToken)
    {
        var attempt = 1;
        while (true)
        {
            try
            {
                return await RecordOnceAsync(deviceId, date, reported, cancellationToken).ConfigureAwait(false);
            }
            catch (Exception exception) when (exception is ConflictException or UniqueConstraintViolationException && attempt < Attempts)
            {
                unitOfWork.DiscardChanges();
                attempt++;
            }
        }
    }

    private async Task<Guid> RecordOnceAsync(Guid deviceId, DateOnly date, ZReportTotals? reported, CancellationToken cancellationToken)
    {
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var device = await LoadDeviceAsync(deviceId, cancellationToken).ConfigureAwait(false);
            var now = clock.UtcNow;
            device.LastIssuedAt = now;
            device.LastZClosureAt = now;
            device.LastPingAt = now;
            device.Status = FiscalDeviceStatuses.Online;

            // Saved first: the lock on the device keeps receipts out of the day while it is added up.
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await EnsureClosableAsync(deviceId, date, cancellationToken).ConfigureAwait(false);
            var totals = reported ?? ZClosureCalculator.Totals(
                await day.EmissionsAsync(deviceId, cancellationToken).ConfigureAwait(false),
                await day.ZNumberAsync(deviceId, cancellationToken).ConfigureAwait(false));
            var closure = new DailyCorrispettiviClosure
            {
                FiscalDeviceId = deviceId,
                ClosureDate = date,
                ZReportNumber = totals.ZReportNumber,
                ReceiptsCount = totals.ReceiptsCount,
                VoidsCount = totals.VoidsCount,
                ReturnsCount = totals.ReturnsCount,
                TotalCash = totals.TotalCash,
                TotalElectronicPayment = totals.TotalElectronic,
                TotalAmount = totals.TotalAmount,
                TotalVatBreakdownJson = FiscalJson.Write(totals.VatBreakdown),
                RawZXmlPayload = ClosureXmlBuilder.Build(device, date, totals),
                AdeTransmissionId = totals.TransmissionId,
                TransmissionStatus = totals.TransmissionId is null ? FiscalTransmissionStatuses.Pending : FiscalTransmissionStatuses.Transmitted,
                ClosedByUserId = currentUser.UserId,
                ClosedAt = now,
            };
            await closures.AddAsync(closure, cancellationToken).ConfigureAwait(false);
            closure.CorrispettiviRegisterEntryId = await register.RegisterAsync(closure, totals.VatBreakdown, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return closure.Id;
        }
    }
}
