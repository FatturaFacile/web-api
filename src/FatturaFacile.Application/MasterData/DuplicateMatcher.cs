// <copyright file="DuplicateMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MasterData;

namespace FatturaFacile.Application.MasterData;

/// <summary>Scores the similarity of two partners: the strongest signal plus five points for each further one.</summary>
public static class DuplicateMatcher
{
    /// <summary>The lowest score reported as a duplicate.</summary>
    public const int ReportThreshold = 60;

    /// <summary>The lowest score queued by the batch scan.</summary>
    public const int QueueThreshold = 70;

    private const double FuzzyThreshold = 0.6d;

    /// <summary>Scores two partners.</summary>
    /// <param name="first">The first.</param>
    /// <param name="second">The second.</param>
    /// <returns>The score.</returns>
    public static DuplicateScore Score(PartnerSignature first, PartnerSignature second)
    {
        ArgumentNullException.ThrowIfNull(first);
        ArgumentNullException.ThrowIfNull(second);
        var signals = new List<(string Reason, int Value)>();
        var similarity = PartnerText.Similarity(first.Trigrams, second.Trigrams);
        if (first.VatKeys.Any(k => second.VatKeys.Contains(k, StringComparer.Ordinal)))
        {
            signals.Add((MdmVocabulary.ExactVat, 100));
        }

        if (Same(first.TaxCode, second.TaxCode))
        {
            signals.Add((MdmVocabulary.ExactTaxCode, 95));
        }

        if (Same(first.Iban, second.Iban))
        {
            signals.Add((MdmVocabulary.SameIban, 85));
        }

        if (Same(first.Email, second.Email) || Same(first.Phone, second.Phone) || Same(first.Domain, second.Domain))
        {
            signals.Add((MdmVocabulary.SamePhoneOrDomain, 60));
        }

        if (similarity >= FuzzyThreshold)
        {
            signals.Add((MdmVocabulary.FuzzyName, (int)Math.Round(similarity * 85d, MidpointRounding.AwayFromZero)));
        }

        if (first.Phonetic.Length > 0 && Same(first.Phonetic, second.Phonetic))
        {
            signals.Add((MdmVocabulary.Phonetic, 65));
        }

        var score = signals.Count == 0 ? 0 : Math.Min(100, signals.Max(s => s.Value) + (5 * (signals.Count - 1)));
        return new DuplicateScore(score, [.. signals.Select(s => s.Reason)], Math.Round(similarity, 4, MidpointRounding.AwayFromZero));
    }

    private static bool Same(string? first, string? second) => first is not null && string.Equals(first, second, StringComparison.Ordinal);
}
