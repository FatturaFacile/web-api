// <copyright file="ClosingFailureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// An item whose closing entry the year-end run could not post.
/// </summary>
/// <param name="ItemKey">The key of the item.</param>
/// <param name="Message">The reason the entry was refused.</param>
public sealed record ClosingFailureDto(string ItemKey, string Message);
