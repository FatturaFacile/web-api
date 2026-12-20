// <copyright file="PrintLegalTexts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The fixed legal notices of the Italian invoice; like the courtesy disclaimer they stay in Italian in every language.</summary>
public static class PrintLegalTexts
{
    /// <summary>The notice of an invoice with split payment (art. 17-ter DPR 633/1972).</summary>
    public const string SplitPaymentNotice = "Scissione dei pagamenti (art. 17-ter DPR 633/1972)";

    /// <summary>The notice of an invoice with virtual stamp duty (DM 17 June 2014).</summary>
    public const string StampDutyNotice = "Imposta di bollo assolta in modo virtuale (DM 17 giugno 2014)";
}
