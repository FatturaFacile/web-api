// <copyright file="PayslipMatcher.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>
/// Gives the pages of a payroll PDF to the employees. A page that names two different employees is left unmatched, so
/// that a document is never delivered to the wrong person.
/// </summary>
public static partial class PayslipMatcher
{
    private const int SnippetLength = 160;

    private const int ShortestNumber = 5;

    private static readonly string[] ContinuationMarks = ["pagina 2", "page 2", "seite 2"];

    [GeneratedRegex(@"756[\.\s]?\d{4}[\.\s]?\d{4}[\.\s]?\d{2}", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex AhvPattern { get; }

    [GeneratedRegex("[A-Z]{6}[0-9LMNPQRSTUV]{2}[ABCDEHLMPRST][0-9LMNPQRSTUV]{2}[A-Z][0-9LMNPQRSTUV]{3}[A-Z]", RegexOptions.IgnoreCase, matchTimeoutMilliseconds: 1000)]
    private static partial Regex TaxCodePattern { get; }

    [GeneratedRegex(@"\s+", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SpacePattern { get; }

    /// <summary>Plans the split.</summary>
    /// <param name="pages">The text of every page.</param>
    /// <param name="keys">The identifiers of the employees.</param>
    /// <returns>The plan.</returns>
    public static PayslipPlan Plan(IReadOnlyList<string> pages, IReadOnlyList<PayslipEmployeeKey> keys)
    {
        ArgumentNullException.ThrowIfNull(pages);
        ArgumentNullException.ThrowIfNull(keys);
        var ahv = Index(keys, x => Digits(x.SwissAhvNumber));
        var codes = Index(keys, x => x.ItalianTaxCode?.Trim().ToUpperInvariant());
        var groups = new Dictionary<Guid, (string Type, List<int> Pages)>();
        var unmatched = new List<UnmatchedPageDto>();
        Guid? last = null;
        for (var page = 1; page <= pages.Count; page++)
        {
            var text = pages[page - 1];
            var found = Find(text, ahv, codes, keys);
            var owners = found.Select(x => x.EmployeeId).Distinct().ToList();
            if (owners.Count == 1)
            {
                last = owners[0];
                if (!groups.TryGetValue(owners[0], out var group))
                {
                    group = (found[0].Type, []);
                    groups[owners[0]] = group;
                }

                group.Pages.Add(page);
            }
            else if (owners.Count == 0 && last is { } previous && IsContinuation(text))
            {
                groups[previous].Pages.Add(page);
            }
            else
            {
                last = null;
                unmatched.Add(new UnmatchedPageDto(page, Snippet(text)));
            }
        }

        return new PayslipPlan([.. groups.Select(x => new PayslipPageGroup(x.Key, x.Value.Type, x.Value.Pages))], unmatched);
    }

    private static Dictionary<string, Guid> Index(IReadOnlyList<PayslipEmployeeKey> keys, Func<PayslipEmployeeKey, string?> value) =>
        keys.Select(x => (Key: value(x), x.EmployeeId))
            .Where(x => !string.IsNullOrEmpty(x.Key))
            .GroupBy(x => x.Key!, StringComparer.Ordinal)
            .Where(x => x.Select(y => y.EmployeeId).Distinct().Take(2).Count() == 1)
            .ToDictionary(x => x.Key, x => x.First().EmployeeId, StringComparer.Ordinal);

    private static string? Digits(string? value) => value is null ? null : new string([.. value.Where(char.IsAsciiDigit)]);

    private static List<(Guid EmployeeId, string Type)> Find(string text, Dictionary<string, Guid> ahv, Dictionary<string, Guid> codes, IReadOnlyList<PayslipEmployeeKey> keys)
    {
        var found = new List<(Guid EmployeeId, string Type)>();
        foreach (Match match in AhvPattern.Matches(text))
        {
            if (ahv.TryGetValue(Digits(match.Value)!, out var id))
            {
                found.Add((id, "swiss_ahv"));
            }
        }

        foreach (Match match in TaxCodePattern.Matches(text))
        {
            if (codes.TryGetValue(match.Value.ToUpperInvariant(), out var id))
            {
                found.Add((id, "italian_cf"));
            }
        }

        found.AddRange(keys.Where(x => ContainsNumber(text, x.EmployeeNumber)).Select(x => (x.EmployeeId, "employee_code")));
        return found;
    }

    /// <summary>Looks for an employee number; short or purely numeric ones would match amounts and dates.</summary>
    /// <param name="text">The page.</param>
    /// <param name="number">The employee number.</param>
    /// <returns>True when the page names the number.</returns>
    private static bool ContainsNumber(string text, string number)
    {
        if (number.Length < ShortestNumber || !number.Any(char.IsAsciiLetter))
        {
            return false;
        }

        for (var start = text.IndexOf(number, StringComparison.OrdinalIgnoreCase); start >= 0; start = text.IndexOf(number, start + 1, StringComparison.OrdinalIgnoreCase))
        {
            var end = start + number.Length;
            if ((start == 0 || !IsNumberCharacter(text[start - 1])) && (end == text.Length || !IsNumberCharacter(text[end])))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsNumberCharacter(char value) => char.IsLetterOrDigit(value) || value is '-' or '_';

    private static bool IsContinuation(string text) => ContinuationMarks.Any(x => text.Contains(x, StringComparison.OrdinalIgnoreCase));

    private static string Snippet(string text)
    {
        var flat = SpacePattern.Replace(text, " ").Trim();
        return flat.Length > SnippetLength ? flat[..SnippetLength] : flat;
    }
}
