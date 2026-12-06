// <copyright file="AgingBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// An aging bucket.
/// </summary>
/// <param name="Key">The key ("current", "1_30", ...).</param>
/// <param name="From">The first day past due.</param>
/// <param name="To">The last day past due; empty for the last bucket.</param>
public sealed record AgingBucketDto(
    string Key,
    int From,
    int? To);
