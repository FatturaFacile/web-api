// <copyright file="SettlementBlocker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// Something that stops the final settlement of a chain.
/// </summary>
/// <param name="Code">The kind: open_proforma or held_earnest_money.</param>
/// <param name="Id">The pro-forma link or the deposit.</param>
public sealed record SettlementBlocker(string Code, Guid Id);
