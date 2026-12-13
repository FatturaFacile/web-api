// <copyright file="TransferLineAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Scanning.Workflows;

/// <summary>
/// The scanned quantity assigned to a transfer order line.
/// </summary>
/// <param name="LineId">The line.</param>
/// <param name="Quantity">The good quantity.</param>
/// <param name="DamagedQty">The damaged quantity.</param>
public sealed record TransferLineAllocation(Guid LineId, decimal Quantity, decimal DamagedQty);
