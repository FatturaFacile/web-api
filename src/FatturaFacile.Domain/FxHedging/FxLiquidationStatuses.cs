// <copyright file="FxLiquidationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The statuses of a quarterly liquidation (Laravel "LiquidationStatus") and the types of the notes it issues.</summary>
public static class FxLiquidationStatuses
{
    /// <summary>The liquidation was only simulated; nothing was booked.</summary>
    public const string Simulated = "simulated";

    /// <summary>The liquidation was posted.</summary>
    public const string Posted = "posted";

    /// <summary>The note of a participant that is owed interest by the pool.</summary>
    public const string CreditNote = "credit_note";

    /// <summary>The note of a participant that owes interest to the pool.</summary>
    public const string DebitNote = "debit_note";

    /// <summary>Gets every status.</summary>
    public static IReadOnlyList<string> All { get; } = [Simulated, Posted];
}
