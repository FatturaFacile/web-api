// <copyright file="PosSessionSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The shift an X report is about.</summary>
/// <param name="Id">The shift.</param>
/// <param name="PosTerminalId">The till.</param>
/// <param name="CashierUserId">The cashier.</param>
/// <param name="OpenedAt">When it started.</param>
/// <param name="Status">The status.</param>
public sealed record PosSessionSummaryDto(Guid Id, Guid PosTerminalId, Guid CashierUserId, DateTime OpenedAt, string Status);
