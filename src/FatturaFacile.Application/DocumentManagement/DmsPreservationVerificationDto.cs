// <copyright file="DmsPreservationVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The result of checking the preservation chain.</summary>
public sealed record DmsPreservationVerificationDto
{
    /// <summary>Gets a value indicating whether every link checks out.</summary>
    public bool Valid { get; init; }

    /// <summary>Gets how many links were checked, up to the first broken one.</summary>
    public int LinksChecked { get; init; }

    /// <summary>Gets the position of the first broken link.</summary>
    public int? BrokenAtSequence { get; init; }

    /// <summary>Gets why the link is broken: sequence_gap, previous_hash_mismatch, link_hash_mismatch or package_changed.</summary>
    public string? Reason { get; init; }
}
