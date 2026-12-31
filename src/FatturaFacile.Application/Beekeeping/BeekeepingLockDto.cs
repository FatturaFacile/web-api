// <copyright file="BeekeepingLockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// A hive of an apiary locked by a withdrawal period today.
/// </summary>
/// <param name="HiveId">The hive.</param>
/// <param name="HiveCode">The hive code.</param>
/// <param name="Until">The first date after the withdrawal.</param>
/// <param name="Product">The veterinary product.</param>
/// <param name="DaysLeft">The days left.</param>
public sealed record BeekeepingLockDto(
    Guid HiveId,
    string HiveCode,
    DateOnly Until,
    string Product,
    int DaysLeft);
