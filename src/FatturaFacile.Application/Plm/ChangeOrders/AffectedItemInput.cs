// <copyright file="AffectedItemInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>An affected item as sent.</summary>
public sealed record AffectedItemInput
{
    /// <summary>Gets the item.</summary>
    public Optional<Guid?> MfgItemId { get; init; }

    /// <summary>Gets the new revision.</summary>
    public Optional<string?> ToRevision { get; init; }

    /// <summary>Gets the summary.</summary>
    public Optional<string?> ChangeSummary { get; init; }

    /// <summary>Gets the disposition.</summary>
    public Optional<string?> DispositionRule { get; init; }

    /// <summary>Gets the cutover mode.</summary>
    public Optional<string?> CutoverMode { get; init; }

    /// <summary>Gets the effective date.</summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }

    /// <summary>Gets the cutover lot.</summary>
    public Optional<string?> LotSerialCutover { get; init; }
}
