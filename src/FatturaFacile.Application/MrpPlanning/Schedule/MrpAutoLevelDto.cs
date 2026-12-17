// <copyright file="MrpAutoLevelDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MrpPlanning.Common;

namespace FatturaFacile.Application.MrpPlanning.Schedule;

/// <summary>The result of a capacity levelling.</summary>
public sealed record MrpAutoLevelDto
{
    /// <summary>Gets the run.</summary>
    public MrpRunDto Run { get; init; } = new();

    /// <summary>Gets the overloaded buckets before.</summary>
    public int OverloadedBucketsBefore { get; init; }

    /// <summary>Gets the overloaded buckets after.</summary>
    public int OverloadedBucketsAfter { get; init; }

    /// <summary>Gets the proposals placed again.</summary>
    public int LeveledProposals { get; init; }
}
