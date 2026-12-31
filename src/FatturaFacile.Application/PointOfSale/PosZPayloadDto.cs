// <copyright file="PosZPayloadDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The content stored with a Z report.</summary>
public sealed record PosZPayloadDto : PosFiguresDto
{
    /// <summary>Gets the till.</summary>
    public required PosReceiptTerminalDto Terminal { get; init; }

    /// <summary>Gets the cashier.</summary>
    public required PosCashierDto Cashier { get; init; }

    /// <summary>Gets when the shift started.</summary>
    public DateTime OpenedAt { get; init; }

    /// <summary>Gets when it was closed.</summary>
    public DateTime ClosedAt { get; init; }

    /// <summary>Gets the drawer movements.</summary>
    public IReadOnlyList<PosReportMovementDto> CashMovements { get; init; } = [];
}
