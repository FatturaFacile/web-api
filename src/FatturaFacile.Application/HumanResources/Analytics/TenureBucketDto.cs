// <copyright file="TenureBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Analytics;

/// <summary>The people with a length of service.</summary>
public sealed record TenureBucketDto
{
    /// <summary>Gets the length of service: lt_1, from_1_to_3, from_3_to_5, from_5_to_10 or gte_10.</summary>
    public string Bucket { get; init; } = string.Empty;

    /// <summary>Gets the number of people.</summary>
    public int Employees { get; init; }
}
