// <copyright file="MdmVocabulary.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MasterData;

/// <summary>The stored values of master data management, as the API exposes them.</summary>
public static class MdmVocabulary
{
    /// <summary>The candidate awaits a decision.</summary>
    public const string Pending = "Pending";

    /// <summary>The two records were merged.</summary>
    public const string Merge = "Merge";

    /// <summary>The two records are distinct.</summary>
    public const string KeepBoth = "KeepBoth";

    /// <summary>The candidate was dismissed.</summary>
    public const string Discard = "Discard";

    /// <summary>Found by the batch scan.</summary>
    public const string BatchScan = "batch_scan";

    /// <summary>Found while a partner was being saved.</summary>
    public const string PreSave = "pre_save";

    /// <summary>The VAT or UID numbers are equal.</summary>
    public const string ExactVat = "ExactVatMatch";

    /// <summary>The tax codes are equal.</summary>
    public const string ExactTaxCode = "ExactTaxCodeMatch";

    /// <summary>The names share most of their trigrams.</summary>
    public const string FuzzyName = "FuzzyNameTrigram";

    /// <summary>The names sound alike.</summary>
    public const string Phonetic = "PhoneticMatch";

    /// <summary>The bank account is the same.</summary>
    public const string SameIban = "SameIban";

    /// <summary>The phone, email or email domain is the same.</summary>
    public const string SamePhoneOrDomain = "SamePhoneOrDomain";

    /// <summary>Gets the decisions a reviewer can take.</summary>
    public static IReadOnlyList<string> Decisions { get; } = [Merge, KeepBoth, Discard];

    /// <summary>Gets every resolution state.</summary>
    public static IReadOnlyList<string> Actions { get; } = [Pending, Merge, KeepBoth, Discard];

    /// <summary>Gets the origins of a candidate.</summary>
    public static IReadOnlyList<string> Sources { get; } = [BatchScan, PreSave];
}
