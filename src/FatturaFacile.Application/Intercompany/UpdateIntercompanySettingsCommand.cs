// <copyright file="UpdateIntercompanySettingsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Changes the settings of a group.
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record UpdateIntercompanySettingsCommand(Guid GroupId) : IRequest<IntercompanySettingsDto>
{
    /// <summary>Gets the mirror mode.</summary>
    public string? MirrorMode { get; init; }

    /// <summary>Gets the automatic mirroring flag.</summary>
    public bool? AutoMirror { get; init; }

    /// <summary>Gets the payment synchronisation flag.</summary>
    public bool? SyncPayments { get; init; }

    /// <summary>Gets the netting flag.</summary>
    public bool? NettingEnabled { get; init; }

    /// <summary>Gets the amount tolerance.</summary>
    public decimal? AmountTolerance { get; init; }

    /// <summary>Gets the date tolerance in days.</summary>
    public int? DateToleranceDays { get; init; }

    /// <summary>Gets the default standard.</summary>
    public string? DefaultStandard { get; init; }
}
