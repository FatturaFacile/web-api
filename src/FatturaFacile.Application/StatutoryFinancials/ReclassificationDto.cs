// <copyright file="ReclassificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>How the accounts were reclassified.</summary>
public sealed record ReclassificationDto
{
    /// <summary>Gets the accounts that change side.</summary>
    public IReadOnlyList<BifrontAccountDto> Bifront { get; init; } = [];

    /// <summary>Gets the accounts without a rule.</summary>
    public IReadOnlyList<UnmappedAccountDto> Unmapped { get; init; } = [];

    /// <summary>Gets the warnings.</summary>
    public IReadOnlyList<ReclassificationWarningDto> Warnings { get; init; } = [];
}
