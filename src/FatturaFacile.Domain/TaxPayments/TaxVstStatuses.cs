// <copyright file="TaxVstStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>The lifecycle of a Verrechnungssteuer declaration or refund claim.</summary>
public static class TaxVstStatuses
{
    /// <summary>Prepared, not yet sent.</summary>
    public const string Draft = "draft";

    /// <summary>A declaration filed with the ESTV.</summary>
    public const string Declared = "declared";

    /// <summary>A declaration whose tax was paid.</summary>
    public const string Paid = "paid";

    /// <summary>A refund claim filed with the ESTV.</summary>
    public const string Filed = "filed";

    /// <summary>A refund claim whose amount was received.</summary>
    public const string Refunded = "refunded";

    /// <summary>Gets every status accepted as a list filter.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Declared, Paid, Filed, Refunded];
}
