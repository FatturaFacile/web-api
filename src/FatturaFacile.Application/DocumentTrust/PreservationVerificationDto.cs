// <copyright file="PreservationVerificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The result of an integrity check of a package.</summary>
public sealed record PreservationVerificationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the package.</summary>
    public Guid PackageId { get; init; }

    /// <summary>Gets the result: passed or failed.</summary>
    public string Result { get; init; } = string.Empty;

    /// <summary>Gets what started the check: manual or export.</summary>
    public string Trigger { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the manifest is intact.</summary>
    public bool ManifestOk { get; init; }

    /// <summary>Gets how many files were checked.</summary>
    public int CheckedItems { get; init; }

    /// <summary>Gets how many files failed.</summary>
    public int FailedItems { get; init; }

    /// <summary>Gets the failures.</summary>
    public IReadOnlyList<PreservationFailureDto> Failures { get; init; } = [];

    /// <summary>Gets when the check ran.</summary>
    public DateTime VerifiedAt { get; init; }
}
