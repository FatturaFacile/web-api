// <copyright file="MrpCapacityResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>The capacity after a change.</summary>
public sealed record MrpCapacityResultDto
{
    /// <summary>Gets the overloaded buckets.</summary>
    public int OverloadedBuckets { get; init; }

    /// <summary>Gets the highest load.</summary>
    public decimal MaxLoadPercentage { get; init; }

    /// <summary>Gets the day buckets.</summary>
    public int Buckets { get; init; }
}
