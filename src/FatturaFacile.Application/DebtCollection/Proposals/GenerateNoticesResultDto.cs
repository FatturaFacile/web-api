// <copyright file="GenerateNoticesResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Batches;
using FatturaFacile.Application.DebtCollection.Notices;

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>The notices generated from the proposal and the batch that sent them.</summary>
public sealed record GenerateNoticesResultDto
{
    /// <summary>Gets the notices.</summary>
    public IReadOnlyList<NoticeDto> Notices { get; init; } = [];

    /// <summary>Gets the batch, or <see langword="null"/> when the notices were not dispatched.</summary>
    public BatchDto? Batch { get; init; }
}
