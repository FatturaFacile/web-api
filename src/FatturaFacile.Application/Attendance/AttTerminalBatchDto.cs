// <copyright file="AttTerminalBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The outcomes of a batch of swipes, in the order they were sent.</summary>
public sealed record AttTerminalBatchDto
{
    /// <summary>Gets the outcomes.</summary>
    public IReadOnlyList<AttTerminalResultDto> Results { get; init; } = [];

    /// <summary>Gets how many swipes were written.</summary>
    public int Accepted { get; init; }

    /// <summary>Gets how many swipes repeated one that was already written.</summary>
    public int Duplicates { get; init; }

    /// <summary>Gets how many swipes were refused.</summary>
    public int Rejected { get; init; }
}
