// <copyright file="DebtCollectionLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The fixed option lists of the dunning module that the notices, exclusions and payment plans of later slices use.</summary>
public static class DebtCollectionLookups
{
    /// <summary>Gets the dunning levels.</summary>
    public static IReadOnlyList<int> Levels { get; } = [0, 1, 2, 3];

    /// <summary>Gets the exclusion types.</summary>
    public static IReadOnlyList<string> ExclusionTypes { get; } = ["manual", "dispute", "legal_hold"];

    /// <summary>Gets the kinds of notice.</summary>
    public static IReadOnlyList<string> NoticeKinds { get; } = ["reminder", "messa_in_mora"];

    /// <summary>Gets the statuses of a notice.</summary>
    public static IReadOnlyList<string> NoticeStatuses { get; } = ["draft", "queued", "sent", "delivered", "failed", "cancelled"];

    /// <summary>Gets the kinds of PEC receipt.</summary>
    public static IReadOnlyList<string> ReceiptKinds { get; } = ["accettazione", "consegna", "mancata_consegna", "non_accettazione"];

    /// <summary>Gets the currencies.</summary>
    public static IReadOnlyList<string> Currencies { get; } = ["CHF", "EUR"];

    /// <summary>Gets the statuses of a payment plan.</summary>
    public static IReadOnlyList<string> PlanStatuses { get; } = ["active", "completed", "defaulted", "cancelled"];

    /// <summary>Gets the codes of the notice texts.</summary>
    public static IReadOnlyList<string> TemplateCodes { get; } = ["level_0", "level_1", "level_2", "level_3", "messa_in_mora"];
}
