// <copyright file="HcmExpiryListDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Hcm;

/// <summary>What expires within the window, of one kind: the total and the first items.</summary>
/// <param name="Count">How many expire.</param>
/// <param name="Items">The first items, the soonest first.</param>
public sealed record HcmExpiryListDto(int Count, IReadOnlyList<HcmExpiryItemDto> Items)
{
    /// <summary>Gets a list with nothing in it.</summary>
    public static HcmExpiryListDto Empty { get; } = new(0, []);
}
