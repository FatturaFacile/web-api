// <copyright file="SubmitVlmRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// Asks a lift to bring a tray to its bay for a pick, a put-away or a count ("POST /api/v1/wms/vlm/devices/{id}/requests"). The
/// request is sent to the gateway at once; a gateway failure is kept on the request (status "failed") and can be retried.
/// </summary>
/// <param name="DeviceId">The lift.</param>
public sealed record SubmitVlmRequestCommand(Guid DeviceId) : ICommand<VlmRequestDto>
{
    /// <summary>Gets what the lift is asked to do: "pick", "put_away" or "inventory".</summary>
    public Optional<string?> RequestType { get; init; }

    /// <summary>Gets the tray.</summary>
    public Optional<string?> TrayCode { get; init; }

    /// <summary>Gets the bay; 1 when not sent.</summary>
    public Optional<int?> Bay { get; init; }

    /// <summary>Gets the position inside the tray.</summary>
    public Optional<string?> PositionCode { get; init; }

    /// <summary>Gets the stock item.</summary>
    public Optional<Guid?> StockItemId { get; init; }

    /// <summary>Gets the lot.</summary>
    public Optional<Guid?> LotId { get; init; }

    /// <summary>Gets the quantity; required for a pick and a put-away, and with a stock item.</summary>
    public Optional<decimal?> Quantity { get; init; }
}
