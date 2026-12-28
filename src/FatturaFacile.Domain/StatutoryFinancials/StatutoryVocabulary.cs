// <copyright file="StatutoryVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.StatutoryFinancials;

/// <summary>The values stored by the statutory financial statements module.</summary>
public static class StatutoryVocabulary
{
    /// <summary>Italian ordinary scheme (Art. 2424-2425 c.c.).</summary>
    public const string ItOrdinary = "IT_OIC_Ordinario";

    /// <summary>Italian abbreviated scheme (Art. 2435-bis c.c.).</summary>
    public const string ItAbbreviated = "IT_OIC_Abbreviato";

    /// <summary>Italian micro scheme (Art. 2435-ter c.c.).</summary>
    public const string ItMicro = "IT_OIC_Micro";

    /// <summary>Swiss Code of Obligations accounts.</summary>
    public const string ChCo = "CH_CO_Art959";

    /// <summary>Swiss GAAP FER accounts.</summary>
    public const string ChFer = "CH_SwissGaapFer";

    /// <summary>Dossier without statements.</summary>
    public const string Draft = "draft";

    /// <summary>Statements generated.</summary>
    public const string Reclassified = "reclassified";

    /// <summary>Notes populated.</summary>
    public const string NotesPopulated = "notes_populated";

    /// <summary>Package validated.</summary>
    public const string Validated = "validated";

    /// <summary>Locked against changes.</summary>
    public const string Locked = "locked";

    /// <summary>Filed with the register.</summary>
    public const string Filed = "filed";

    /// <summary>Amounts in cents.</summary>
    public const string ExactCents = "ExactCents";

    /// <summary>Amounts in whole euros or francs.</summary>
    public const string IntegerUnits = "IntegerUnits_Euro_Chf";

    /// <summary>Income statement by nature of expense.</summary>
    public const string TotalCost = "total_cost";

    /// <summary>Income statement by function.</summary>
    public const string CostOfSales = "cost_of_sales";

    /// <summary>Indirect cash flow method.</summary>
    public const string Indirect = "indirect";

    /// <summary>Direct cash flow method.</summary>
    public const string Direct = "direct";

    /// <summary>No validation has run.</summary>
    public const string ValidationNotRun = "not_run";

    /// <summary>The last validation found errors.</summary>
    public const string ValidationInvalid = "invalid";

    /// <summary>The last validation passed.</summary>
    public const string ValidationValid = "valid";

    /// <summary>The last validation passed with warnings.</summary>
    public const string ValidationWarnings = "warnings";

    /// <summary>Gets the accounting standards.</summary>
    public static IReadOnlyList<string> Standards { get; } = [ItOrdinary, ItAbbreviated, ItMicro, ChCo, ChFer];

    /// <summary>Gets the statuses in the order of the lifecycle.</summary>
    public static IReadOnlyList<string> Statuses { get; } = [Draft, Reclassified, NotesPopulated, Validated, Locked, Filed];

    /// <summary>Gets the rounding modes.</summary>
    public static IReadOnlyList<string> RoundingModes { get; } = [ExactCents, IntegerUnits];

    /// <summary>Gets the income statement methods.</summary>
    public static IReadOnlyList<string> IncomeStatementMethods { get; } = [TotalCost, CostOfSales];

    /// <summary>Gets the cash flow methods.</summary>
    public static IReadOnlyList<string> CashFlowMethods { get; } = [Indirect, Direct];

    /// <summary>Gets the languages of a dossier.</summary>
    public static IReadOnlyList<string> Languages { get; } = ["it", "en", "de", "fr"];

    /// <summary>Tells whether a dossier in the status can still be changed.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> before the dossier is locked.</returns>
    public static bool IsEditable(string status) =>
        !string.Equals(status, Locked, StringComparison.Ordinal) && !string.Equals(status, Filed, StringComparison.Ordinal);
}
