// <copyright file="TranslationProtection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>
/// The fiscal protection of the system dictionary: statutory wording is blocked, the interface labels of fiscal concepts
/// (QR-bill, SDI, Natura, MWST, LIVA, DPR 633/72) need an acknowledgement.
/// </summary>
public static partial class TranslationProtection
{
    /// <summary>A text that may never be changed.</summary>
    public const string Block = "BLOCK";

    /// <summary>A text whose change needs an acknowledgement.</summary>
    public const string Warn = "WARN";

    private const string StatutoryReason = "I18N_CUSTOMIZER.PROTECTION.REASON_STATUTORY";
    private const string LabelReason = "I18N_CUSTOMIZER.PROTECTION.REASON_FISCAL_LABEL";

    [GeneratedRegex(
        @"^GL\.VAT_MWST_|QR_BILL|DPR_633|\.SDI_|_SDI$|_SDI_|_NATURA_|\.NATURA_|\.NATURA$|_MWST_|\.MWST_|_MWST$|_LIVA_|\.LIVA_|_LIVA$",
        RegexOptions.ExplicitCapture | RegexOptions.NonBacktracking)]
    private static partial Regex FiscalLabel { get; }

    /// <summary>Decides the protection of a key.</summary>
    /// <param name="key">The key.</param>
    /// <param name="isLocked">Whether the system row is locked.</param>
    /// <returns>The decision.</returns>
    public static ProtectionDecision Decide(string key, bool isLocked)
    {
        ArgumentNullException.ThrowIfNull(key);
        var label = FiscalLabel.IsMatch(key) ? new ProtectionDecision(Warn, LabelReason) : new ProtectionDecision(Mode: null, ReasonKey: null);
        return isLocked || key.StartsWith("statutory.", StringComparison.Ordinal) ? new ProtectionDecision(Block, StatutoryReason) : label;
    }
}
