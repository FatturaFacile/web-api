// <copyright file="PayablesAgingBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// The days covered by an aging bucket.
/// </summary>
/// <param name="Key">The key of the bucket.</param>
/// <param name="From">The first day past due.</param>
/// <param name="To">The last day past due; <see langword="null"/> for the last bucket.</param>
public sealed record PayablesAgingBucketDto(string Key, int From, int? To);
