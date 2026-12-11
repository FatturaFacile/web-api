// <copyright file="VersionEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The change a subscription version records.
/// </summary>
/// <param name="EffectiveDate">The day the change takes effect.</param>
/// <param name="ChangeType">The kind of change, see <see cref="Domain.SubscriptionBilling.SubscriptionChangeTypes"/>.</param>
/// <param name="MrrBefore">The monthly recurring revenue before.</param>
/// <param name="MrrAfter">The monthly recurring revenue after.</param>
/// <param name="Reason">Why the subscription changed.</param>
public sealed record VersionEntry(DateOnly EffectiveDate, string ChangeType, decimal MrrBefore, decimal MrrAfter, string Reason)
{
    /// <summary>Gets the proration of the change: positive when invoiced, negative when credited.</summary>
    public decimal Proration { get; init; }

    /// <summary>Gets what is added to the snapshot: the documents of the change and the figures before and after.</summary>
    public IReadOnlyDictionary<string, string>? Extra { get; init; }
}
