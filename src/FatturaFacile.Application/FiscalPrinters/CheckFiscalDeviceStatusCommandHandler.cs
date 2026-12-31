// <copyright file="CheckFiscalDeviceStatusCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>
/// Handles <see cref="CheckFiscalDeviceStatusCommand"/>. A silent device is "Offline"; a past day still open asks for a Z closure; a device
/// behind the bridge reports nothing, so its last state is returned.
/// </summary>
/// <param name="devices">The devices.</param>
/// <param name="gateway">The device gateway.</param>
/// <param name="day">The open day.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CheckFiscalDeviceStatusCommandHandler(IRepository<FiscalPrinterDevice> devices, FiscalDeviceGateway gateway, FiscalOpenDay day, IDateTimeProvider clock, IUnitOfWork unitOfWork) : IRequestHandler<CheckFiscalDeviceStatusCommand, FiscalDeviceStatusDto>
{
    private const int MemoryNearFullPercent = 90;

    /// <inheritdoc/>
    public Task<FiscalDeviceStatusDto> Handle(CheckFiscalDeviceStatusCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DeviceStatusReport Resolve(DeviceStatusReport report, bool overdue)
    {
        var due = report.ZClosureRequired || overdue;
        var state = report.Status;
        if (string.Equals(state, FiscalDeviceStatuses.Online, StringComparison.Ordinal))
        {
            if (due)
            {
                state = FiscalDeviceStatuses.ZClosureRequired;
            }
            else if (!report.PaperOk)
            {
                state = FiscalDeviceStatuses.PaperOut;
            }
            else if (report.FiscalMemoryUsedPercent >= MemoryNearFullPercent)
            {
                state = FiscalDeviceStatuses.FiscalMemoryNearFull;
            }
        }

        return report with { Status = state, ZClosureRequired = due };
    }

    private async Task<FiscalDeviceStatusDto> HandleCoreAsync(CheckFiscalDeviceStatusCommand request, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalPrinterDevice), request.Id);
        var mode = gateway.Mode(device);
        var pending = await day.PendingClosureDatesAsync(device, clock.UtcNow, cancellationToken).ConfigureAwait(false);
        DeviceStatusReport report;
        if (string.Equals(mode, FiscalDeviceGateway.Bridge, StringComparison.Ordinal))
        {
            report = new DeviceStatusReport(device.Status, FirmwareVersion: null, 0, PaperOk: true, string.Equals(device.Status, FiscalDeviceStatuses.ZClosureRequired, StringComparison.Ordinal));
        }
        else
        {
            report = await AskAsync(device, mode, pending.Count > 0, cancellationToken).ConfigureAwait(false);
            device.Status = report.Status;
            device.LastPingAt = string.Equals(report.Status, FiscalDeviceStatuses.Offline, StringComparison.Ordinal) ? device.LastPingAt : clock.UtcNow;
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return new FiscalDeviceStatusDto
        {
            DeviceId = device.Id,
            Status = report.Status,
            FirmwareVersion = report.FirmwareVersion,
            FiscalMemoryUsedPercent = report.FiscalMemoryUsedPercent,
            ZClosureRequired = report.ZClosureRequired,
            PaperOk = report.PaperOk,
            PendingZClosureDates = pending,
            CheckedAt = clock.UtcNow,
            Transport = mode,
        };
    }

    private async Task<DeviceStatusReport> AskAsync(FiscalPrinterDevice device, string mode, bool overdue, CancellationToken cancellationToken)
    {
        var builder = gateway.Builder(device);
        string response;
        if (string.Equals(mode, FiscalDeviceGateway.Simulated, StringComparison.Ordinal))
        {
            var simulated = new DeviceStatusReport(overdue ? FiscalDeviceStatuses.ZClosureRequired : FiscalDeviceStatuses.Online, "SIM-1.0", 3, PaperOk: true, overdue);
            response = builder.SimulateStatusResponse(simulated);
        }
        else
        {
            try
            {
                response = await gateway.ExchangeAsync(device, "status", builder.BuildStatusRequest(), cancellationToken).ConfigureAwait(false);
            }
            catch (FiscalDeviceUnreachableException)
            {
                return new DeviceStatusReport(FiscalDeviceStatuses.Offline, FirmwareVersion: null, 0, PaperOk: true, overdue);
            }
        }

        return Resolve(builder.ParseStatus(response), overdue);
    }
}
