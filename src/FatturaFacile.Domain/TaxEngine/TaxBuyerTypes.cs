// <copyright file="TaxBuyerTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxEngine;

/// <summary>Fiscal profiles of the buyer.</summary>
public static class TaxBuyerTypes
{
    /// <summary>The "B2B_ValidViesOrUid" value.</summary>
    public const string Business = "B2B_ValidViesOrUid";

    /// <summary>The "B2C_PrivateConsumer" value.</summary>
    public const string Consumer = "B2C_PrivateConsumer";

    /// <summary>The "PublicAdmin_SplitPayment" value.</summary>
    public const string PublicAdministration = "PublicAdmin_SplitPayment";

    /// <summary>The "HabitualExporter_LetteraIntento" value.</summary>
    public const string HabitualExporter = "HabitualExporter_LetteraIntento";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Business, Consumer, PublicAdministration, HabitualExporter];
}
