// <copyright file="LotTraceSerialDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// A serial number of a lot in the traceability tree.
/// </summary>
/// <param name="SerialId">The serial number record.</param>
/// <param name="SerialNumber">The serial number.</param>
/// <param name="Status">The status ("in_stock", ...).</param>
/// <param name="ComplianceStatus">The compliance status ("released" when it was never restricted).</param>
public sealed record LotTraceSerialDto(Guid SerialId, string SerialNumber, string Status, string ComplianceStatus);
