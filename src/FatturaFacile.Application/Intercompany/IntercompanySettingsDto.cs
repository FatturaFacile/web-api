// <copyright file="IntercompanySettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The intercompany settings of a group.
/// </summary>
public sealed record IntercompanySettingsDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the group.</summary>
    public Guid GroupId { get; init; }

    /// <summary>Gets the mirror mode.</summary>
    public string MirrorMode { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether documents are mirrored automatically.</summary>
    public bool AutoMirror { get; init; }

    /// <summary>Gets or initializes a value indicating whether payments are carried to the mirrors.</summary>
    public bool SyncPayments { get; init; }

    /// <summary>Gets or initializes a value indicating whether netting is allowed.</summary>
    public bool NettingEnabled { get; init; }

    /// <summary>Gets the amount tolerance.</summary>
    public string AmountTolerance { get; init; } = string.Empty;

    /// <summary>Gets the date tolerance in days.</summary>
    public int DateToleranceDays { get; init; }

    /// <summary>Gets the default standard.</summary>
    public string DefaultStandard { get; init; } = string.Empty;
}
