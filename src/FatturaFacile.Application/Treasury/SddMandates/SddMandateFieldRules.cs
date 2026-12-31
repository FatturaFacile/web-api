// <copyright file="SddMandateFieldRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Treasury.SddMandates;

/// <summary>The rules shared by the signature and the amendment of a mandate.</summary>
public static partial class SddMandateFieldRules
{
    [GeneratedRegex(@"^[A-Za-z0-9+?/\-:().,' ]+$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Reference { get; }

    [GeneratedRegex(@"^[A-Za-z]{6}[A-Za-z2-9][A-NP-Za-np-z0-9](?:[A-Za-z0-9]{3})?$", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Bic { get; }

    /// <summary>Checks the reference, the BIC and the days of notice.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="reference">The reference.</param>
    /// <param name="bic">The BIC.</param>
    /// <param name="noticeDays">The days of notice.</param>
    public static void Check(ICollection<ValidationFailure> failures, string? reference, string? bic, int? noticeDays)
    {
        if (reference is not null && !Reference.IsMatch(reference))
        {
            ContractRules.Add(failures, "mandate_reference", "The mandate reference field format is invalid.");
        }

        if (bic is not null && !Bic.IsMatch(bic))
        {
            ContractRules.Add(failures, "debtor_bic", "The debtor bic field format is invalid.");
        }

        if (noticeDays is < 1 or > 60)
        {
            ContractRules.Add(failures, "notice_days", "The notice days field must be between 1 and 60.");
        }
    }
}
