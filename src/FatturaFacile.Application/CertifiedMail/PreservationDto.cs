// <copyright file="PreservationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The preservation of a message.
/// </summary>
public sealed class PreservationDto
{
    /// <summary>Gets or sets the state.</summary>
    public string State { get; set; } = string.Empty;

    /// <summary>Gets or sets the batch.</summary>
    public Guid? BatchId { get; set; }

    /// <summary>Gets or sets the preservation.</summary>
    public DateTime? PreservedAt { get; set; }

    /// <summary>Gets or sets the checksum.</summary>
    public string? Hash { get; set; }
}
