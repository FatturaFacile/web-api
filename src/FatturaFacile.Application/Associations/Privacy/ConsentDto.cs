// <copyright file="ConsentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>A consent with its proof.</summary>
public sealed record ConsentDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid? MemberId { get; init; }

    /// <summary>Gets the contact.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the processing activity.</summary>
    public Guid ActivityId { get; init; }

    /// <summary>Gets the purpose.</summary>
    public string Purpose { get; init; } = string.Empty;

    /// <summary>Gets how it was collected.</summary>
    public string Method { get; init; } = string.Empty;

    /// <summary>Gets the version of the text shown.</summary>
    public string TextVersion { get; init; } = string.Empty;

    /// <summary>Gets the proof.</summary>
    public string? Proof { get; init; }

    /// <summary>Gets the SHA-256 of the proof.</summary>
    public string ProofHash { get; init; } = string.Empty;

    /// <summary>Gets when it was given.</summary>
    public DateTime GivenAt { get; init; }

    /// <summary>Gets when it was withdrawn.</summary>
    public DateTime? WithdrawnAt { get; init; }

    /// <summary>Gets the user who recorded it.</summary>
    public Guid? RecordedBy { get; init; }
}
