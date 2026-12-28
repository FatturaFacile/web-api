// <copyright file="HiveLockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The withdrawal lock of a hive today.
/// </summary>
/// <param name="Until">The first date after the withdrawal.</param>
/// <param name="Product">The veterinary product.</param>
/// <param name="DaysLeft">The days left.</param>
public sealed record HiveLockDto(DateOnly Until, string Product, int DaysLeft);
