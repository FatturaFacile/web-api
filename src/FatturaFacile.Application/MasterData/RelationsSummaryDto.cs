// <copyright file="RelationsSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>The rows moved and kept by a merge.</summary>
/// <param name="Repointed">Rows moved per table column.</param>
/// <param name="Retained">Rows left on the archived partner per table column.</param>
/// <param name="Other">Moved rows that are not invoices, orders or ledger entries.</param>
public sealed record RelationsSummaryDto(IReadOnlyDictionary<string, int> Repointed, IReadOnlyDictionary<string, int> Retained, int Other);
