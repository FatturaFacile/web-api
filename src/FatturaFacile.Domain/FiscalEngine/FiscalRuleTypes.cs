// <copyright file="FiscalRuleTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FiscalEngine;

/// <summary>
/// The kinds of effective-dated fiscal rule (Laravel "FiscalRule::Types").
/// </summary>
public static class FiscalRuleTypes
{
    /// <summary>A VAT rate.</summary>
    public const string VatRate = "vat_rate";

    /// <summary>A box of a VAT return form.</summary>
    public const string VatBox = "vat_box";

    /// <summary>A stamp duty figure.</summary>
    public const string StampDuty = "stamp_duty";

    /// <summary>A tax withheld at source.</summary>
    public const string WithholdingTax = "withholding_tax";

    /// <summary>A deadline.</summary>
    public const string Deadline = "deadline";

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [VatRate, VatBox, StampDuty, WithholdingTax, Deadline];
}
