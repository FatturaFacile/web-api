// <copyright file="AccrualItemKey.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// The key of an item of the schedule, as the closing entries are asked for it: its source type and its line.
/// </summary>
/// <param name="SourceType">The source type.</param>
/// <param name="SourceLineId">The line of the source document.</param>
public sealed record AccrualItemKey(string? SourceType, Guid? SourceLineId);
