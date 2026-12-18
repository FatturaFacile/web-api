// <copyright file="HcmCountDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Hcm;

/// <summary>A count of employees by a key (an employment type, for instance).</summary>
/// <param name="Key">The key.</param>
/// <param name="Count">The employees.</param>
public sealed record HcmCountDto(string Key, int Count);
