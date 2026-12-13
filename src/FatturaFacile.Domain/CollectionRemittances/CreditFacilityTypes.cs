// <copyright file="CreditFacilityTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CollectionRemittances;

/// <summary>The kinds of credit facility.</summary>
public static class CreditFacilityTypes
{
    /// <summary>Ri.Ba. "salvo buon fine".</summary>
    public const string SbfRiba = "SBF_RIBA";

    /// <summary>Invoice advance.</summary>
    public const string InvoiceAdvance = "INVOICE_ADVANCE";

    /// <summary>Factoring without recourse.</summary>
    public const string FactoringProSoluto = "FACTORING_PRO_SOLUTO";

    /// <summary>Factoring with recourse.</summary>
    public const string FactoringProSolvendo = "FACTORING_PRO_SOLVENDO";

    /// <summary>Gets every facility.</summary>
    public static IReadOnlyList<string> All { get; } = [SbfRiba, InvoiceAdvance, FactoringProSoluto, FactoringProSolvendo];
}
