// <copyright file="ScanTerminalCountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Terminal;

/// <summary>
/// Handles <see cref="ScanTerminalCountCommand"/> (the legacy "WarehouseTerminalService::count"): records the counted quantity on the
/// line of the bin, item and lot, adding a line with no expected stock for goods found where none were expected. A blind session never
/// answers with the difference, which would give the system quantity away.
/// </summary>
/// <param name="runner">The runner that applies a scan once.</param>
/// <param name="resolver">The resolver of the scanned codes.</param>
/// <param name="sessions">The count sessions.</param>
/// <param name="lines">The count lines.</param>
/// <param name="recorder">The recorder of the counts.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="currentUser">The current user.</param>
public sealed class ScanTerminalCountCommandHandler(
    TerminalScanRunner runner,
    TerminalCodeResolver resolver,
    IRepository<InventoryCountSession> sessions,
    IRepository<InventoryCountLine> lines,
    InventoryCountRecorder recorder,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser)
    : IRequestHandler<ScanTerminalCountCommand, IReadOnlyDictionary<string, object?>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyDictionary<string, object?>> Handle(ScanTerminalCountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Payload(ScanTerminalCountCommand command) =>
        new(StringComparer.Ordinal)
        {
            ["device_id"] = command.DeviceId.Value,
            ["client_scan_id"] = command.ClientScanId.Value,
            ["session_id"] = command.SessionId.Value,
            ["item_code"] = command.ItemCode.Value,
            ["bin_code"] = command.BinCode.Value,
            ["quantity"] = command.Quantity.Value,
            ["lot_number"] = command.LotNumber.Value,
        };

    private Task<IReadOnlyDictionary<string, object?>> HandleCoreAsync(ScanTerminalCountCommand command, CancellationToken cancellationToken) =>
        runner.RunAsync(
            StockTerminalScan.Count,
            command.DeviceId.Value!,
            command.ClientScanId.Value!,
            Payload(command),
            scanId => CountAsync(command, scanId, cancellationToken),
            cancellationToken);

    private async Task<IReadOnlyDictionary<string, object?>> CountAsync(ScanTerminalCountCommand command, Guid scanId, CancellationToken cancellationToken)
    {
        var sessionId = command.SessionId.Value!.Value;
        var session = await sessions.GetByIdAsync(sessionId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For(nameof(InventoryCountSession), sessionId);
        if (!session.AcceptsCounts())
        {
            throw InventoryTerminalErrors.ClosedSession();
        }

        var scanned = await resolver.ItemAsync(command.ItemCode.Value!, cancellationToken).ConfigureAwait(false);
        var bin = await resolver.BinAsync("bin_code", command.BinCode.Value!, cancellationToken).ConfigureAwait(false);
        var item = scanned.Item;
        var lotNumber = command.LotNumber.Value ?? scanned.LotNumber;
        var lot = lotNumber is null ? null : await resolver.LotAsync(item, lotNumber, cancellationToken).ConfigureAwait(false);
        var binId = bin.Id;
        var itemId = item.Id;
        var lotId = lot?.Id;
        var line = (await lines.ListAsync(l => l.InventoryCountSessionId == sessionId && l.WarehouseBinId == binId && l.StockItemId == itemId && l.LotId == lotId, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.Id)
            .FirstOrDefault();
        if (line is null)
        {
            line = new InventoryCountLine(sessionId, binId, itemId, lotId, systemQuantity: 0m, StockLedgerPoster.UnitCostOf(0m, item));
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        var record = new CountRecord(line.Id, command.Quantity.Value!.Value, scanId, Notes: null, command.DeviceId.Value);
        var counted = await recorder.RecordAsync(session, record, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["count_line_id"] = counted.Id,
            ["discrepancy_quantity"] = session.IsBlind ? null : counted.DiscrepancyQuantity.ToString("0.0000", CultureInfo.InvariantCulture),
        };
    }
}
