// <copyright file="CrossDockAdr.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Wms;

/// <summary>
/// The outcome of the ADR assessment stored with a cross-dock order.
/// </summary>
/// <param name="HasDangerousGoods">Whether the load carries dangerous goods.</param>
/// <param name="TotalPoints">The ADR points total.</param>
/// <param name="RequiresFullAdr">Whether the full ADR rules apply.</param>
/// <param name="Blocked">Whether the goods must not be loaded together.</param>
/// <param name="Assessment">The full assessment as JSON.</param>
public sealed record CrossDockAdr(bool HasDangerousGoods, decimal TotalPoints, bool RequiresFullAdr, bool Blocked, string Assessment);
