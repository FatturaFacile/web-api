// <copyright file="NetSalaryTariffCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.PayrollManagement;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>
/// The withholding tax codes of a situation: tariff letter, number of children and church tax (Y or N), as the record format of
/// the federal tax administration defines them.
/// </summary>
internal static class NetSalaryTariffCodes
{
    private const int MaximumChildren = 9;

    /// <summary>
    /// Gets the codes to look up, the exact one first: then the other church setting (some cantons publish only one of the two),
    /// then fewer children (some cantons publish fewer than nine).
    /// </summary>
    /// <param name="input">The situation.</param>
    /// <param name="rules">The frontier rules, which pair the ordinary letters with the ones of the new regime.</param>
    /// <returns>The codes in order of preference.</returns>
    public static IReadOnlyList<string> Candidates(NetSalaryInput input, FrontierRules rules)
    {
        var letter = input.Married ? Married(input.SpouseWorks) : Single(input.Children.GetValueOrDefault());
        var singleParent = string.Equals(letter, "H", StringComparison.Ordinal);
        if (string.Equals(input.Situation, NetSalarySituations.CrossBorderNew, StringComparison.Ordinal))
        {
            letter = rules.NewRegimeTariffs[rules.OldRegimeTariffs.ToList().IndexOf(letter)];
        }

        List<string> codes = [];
        var children = Math.Clamp(input.Children.GetValueOrDefault(), 0, MaximumChildren);
        for (var count = children; count >= (singleParent ? 1 : 0); count--)
        {
            var stem = letter + count.ToString(CultureInfo.InvariantCulture);
            codes.Add(stem + (input.Church ? "Y" : "N"));
            codes.Add(stem + (input.Church ? "N" : "Y"));
        }

        return codes;
    }

    private static string Married(bool spouseWorks) => spouseWorks ? "C" : "B";

    private static string Single(int children) => children > 0 ? "H" : "A";
}
