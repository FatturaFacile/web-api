// <copyright file="NoticeGroupFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>A group of the proposal as it is sent to generate its notice.</summary>
public sealed record NoticeGroupFields
{
    /// <summary>Gets the customer.</summary>
    public Optional<Guid?> CustomerId { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the dunning level, 0 to 3.</summary>
    public Optional<int?> Level { get; init; }

    /// <summary>Gets the open items, as identifiers.</summary>
    public Optional<IReadOnlyList<string>?> ReceivableItemIds { get; init; }
}
