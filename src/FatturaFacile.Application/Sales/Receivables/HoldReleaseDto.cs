// <copyright file="HoldReleaseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The answer to the release of an order hold.
/// </summary>
/// <param name="HoldId">The hold.</param>
/// <param name="Status">The status of the hold.</param>
public sealed record HoldReleaseDto(
    string HoldId,
    string Status);
