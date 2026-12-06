// <copyright file="ClosingSkipDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// An item the year-end run skipped.
/// </summary>
/// <param name="ItemKey">The key of the item.</param>
/// <param name="Reason">The reason.</param>
public sealed record ClosingSkipDto(string ItemKey, string Reason);
