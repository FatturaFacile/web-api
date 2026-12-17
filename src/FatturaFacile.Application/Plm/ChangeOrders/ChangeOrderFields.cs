// <copyright file="ChangeOrderFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>The fields of the change order form.</summary>
public record ChangeOrderFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the change type.</summary>
    public Optional<string?> ChangeType { get; init; }

    /// <summary>Gets the priority.</summary>
    public Optional<string?> Priority { get; init; }

    /// <summary>Gets the change reason.</summary>
    public Optional<string?> ChangeReason { get; init; }

    /// <summary>Gets the safety flag.</summary>
    public Optional<bool?> IsSafetyImmediateCutover { get; init; }

    /// <summary>Gets the stock disposition.</summary>
    public Optional<string?> ExistingStockDispositionRule { get; init; }

    /// <summary>Gets the cutover text.</summary>
    public Optional<string?> EffectiveDateOrLotCutover { get; init; }

    /// <summary>Gets the cutover lot.</summary>
    public Optional<string?> LotSerialCutoverCode { get; init; }

    /// <summary>Gets the effective date.</summary>
    public Optional<DateOnly?> EffectiveDate { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }

    /// <summary>Gets the approvers in the order they decide.</summary>
    public Optional<IReadOnlyList<string>?> Approvers { get; init; }

    /// <summary>Gets the affected items.</summary>
    public Optional<IReadOnlyList<AffectedItemInput>?> AffectedItems { get; init; }

    /// <summary>Gets the affected bills.</summary>
    public Optional<IReadOnlyList<AffectedBomInput>?> AffectedBoms { get; init; }
}
