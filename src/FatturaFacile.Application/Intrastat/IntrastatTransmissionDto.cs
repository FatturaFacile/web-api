// <copyright file="IntrastatTransmissionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intrastat;

/// <summary>An attempt to transmit a declaration.</summary>
public sealed record IntrastatTransmissionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the declaration.</summary>
    public Guid DeclarationId { get; init; }

    /// <summary>Gets the transmission channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the name of the file that was built.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>Gets the SHA-256 digest of the file.</summary>
    public string ContentSha256 { get; init; } = string.Empty;

    /// <summary>Gets the outcome of the attempt.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the protocol number the channel answered with.</summary>
    public string? ProtocolNumber { get; init; }

    /// <summary>Gets what the channel or the checks said about the attempt.</summary>
    public string? Detail { get; init; }

    /// <summary>Gets when the attempt was made.</summary>
    public DateTime AttemptedAt { get; init; }

    /// <summary>Gets the user who made the attempt.</summary>
    public Guid? AttemptedBy { get; init; }
}
