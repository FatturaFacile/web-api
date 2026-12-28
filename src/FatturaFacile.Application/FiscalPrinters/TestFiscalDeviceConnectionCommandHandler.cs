// <copyright file="TestFiscalDeviceConnectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.FiscalPrinters;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.FiscalPrinters;

/// <summary>Handles <see cref="TestFiscalDeviceConnectionCommand"/>.</summary>
/// <param name="devices">The devices.</param>
/// <param name="gateway">The device gateway.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class TestFiscalDeviceConnectionCommandHandler(IRepository<FiscalPrinterDevice> devices, FiscalDeviceGateway gateway, IDateTimeProvider clock, IUnitOfWork unitOfWork) : IRequestHandler<TestFiscalDeviceConnectionCommand, FiscalConnectionTestDto>
{
    /// <inheritdoc/>
    public Task<FiscalConnectionTestDto> Handle(TestFiscalDeviceConnectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<FiscalConnectionTestDto> HandleCoreAsync(TestFiscalDeviceConnectionCommand request, CancellationToken cancellationToken)
    {
        var device = await devices.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(FiscalPrinterDevice), request.Id);
        var result = await PingAsync(device, cancellationToken).ConfigureAwait(false);
        if (!result.Reachable)
        {
            device.Status = FiscalDeviceStatuses.Offline;
        }
        else
        {
            device.Status = string.Equals(device.Status, FiscalDeviceStatuses.Offline, StringComparison.Ordinal) ? FiscalDeviceStatuses.Online : device.Status;
            device.LastPingAt = clock.UtcNow;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }

    private async Task<FiscalConnectionTestDto> PingAsync(FiscalPrinterDevice device, CancellationToken cancellationToken)
    {
        var mode = gateway.Mode(device);
        if (!string.Equals(mode, FiscalDeviceGateway.Network, StringComparison.Ordinal))
        {
            return new FiscalConnectionTestDto(Reachable: true, LatencyMs: null, mode, mode);
        }

        var started = Stopwatch.GetTimestamp();
        try
        {
            await gateway.ProbeAsync(device, cancellationToken).ConfigureAwait(false);
        }
        catch (FiscalDeviceUnreachableException exception)
        {
            return new FiscalConnectionTestDto(Reachable: false, LatencyMs: null, mode, exception.Message);
        }

        return new FiscalConnectionTestDto(Reachable: true, (int)Stopwatch.GetElapsedTime(started).TotalMilliseconds, mode, "ok");
    }
}
