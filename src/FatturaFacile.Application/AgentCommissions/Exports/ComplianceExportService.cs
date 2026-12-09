// <copyright file="ComplianceExportService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.AgentCommissions.Exports;

/// <summary>
/// Structured exports for the compliance filings of the agents (Laravel "ComplianceExportService"), as semicolon separated CSV:
/// the Certificazione Unica (CU) summary and the Enasarco quarterly payment trace. CU follows the cash principle: only statements
/// paid in the year count. The Enasarco trace follows the quarter of the period of every approved, invoiced or paid statement.
/// The CU causal of an agent is Q for a single-mandate and R for a multi-mandate agent, as in the instructions of the form.
/// </summary>
/// <param name="statements">The statements.</param>
/// <param name="profiles">The agent profiles.</param>
/// <param name="representatives">The sales representatives.</param>
/// <param name="translator">The translator of the headers.</param>
public sealed class ComplianceExportService(
    IRepository<Statement> statements,
    IRepository<AgentProfile> profiles,
    IRepository<SalesRepresentative> representatives,
    ITranslator translator)
{
    /// <summary>The causal of a single-mandate agent.</summary>
    public const string SingleMandateCausal = "Q";

    /// <summary>The causal of every other agent.</summary>
    public const string MultiMandateCausal = "R";

    private static readonly string[] SupportedLanguages = ["it", "en", "de", "fr"];

    private static readonly (string Key, string Fallback)[] CuHeaders =
    [
        ("year", "Year"),
        ("agent", "Agent"),
        ("tax_code", "Tax code"),
        ("vat_number", "VAT number"),
        ("causal", "CU causal"),
        ("gross", "Gross commissions"),
        ("withholding_base", "Withholding base"),
        ("withholding", "Withholding applied"),
        ("enasarco_agent", "Enasarco contribution, agent share"),
        ("statements", "Statements"),
    ];

    private static readonly (string Key, string Fallback)[] EnasarcoHeaders =
    [
        ("year", "Year"),
        ("quarter", "Quarter"),
        ("registration", "Enasarco registration"),
        ("agent", "Agent"),
        ("tax_code", "Tax code"),
        ("mandate", "Mandate"),
        ("base", "Commissions subject"),
        ("agent_contribution", "Agent contribution"),
        ("company_contribution", "Company contribution"),
        ("firr", "FIRR"),
        ("statements", "Statements"),
    ];

    /// <summary>
    /// Resolves the language of the headers: the requested one when it is Italian, English, German or French, "it" for any other
    /// value, and the language of the request when none is requested.
    /// </summary>
    /// <param name="requested">The requested language, or <see langword="null"/>.</param>
    /// <returns>The locale, or <see langword="null"/> for the language of the request.</returns>
    public static LocaleCode? LocaleOf(string? requested)
    {
        var text = QueryText.Clean(requested);
        var language = text is not null && SupportedLanguages.Contains(text, StringComparer.Ordinal) ? text : "it";
        return text is null ? null : LocaleCode.ResolveBestMatch(language);
    }

    /// <summary>Builds the Certificazione Unica summary of a year.</summary>
    /// <param name="year">The year of the payment.</param>
    /// <param name="locale">The language of the headers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes of the CSV file.</returns>
    public async Task<byte[]> CuAsync(int year, LocaleCode? locale, CancellationToken cancellationToken)
    {
        var start = new DateTime(year, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        var end = start.AddYears(1);
        var paid = (await statements
                .ListAsync(s => s.Status == StatementStatuses.Paid && s.PaidAt >= start && s.PaidAt < end, cancellationToken)
                .ConfigureAwait(false))
            .OrderBy(s => s.Id.ToString(), StringComparer.Ordinal)
            .ToList();
        var (people, byProfile) = await LoadAgentsAsync(paid, cancellationToken).ConfigureAwait(false);
        var rows = new List<IReadOnlyList<string>> { await HeaderAsync("cu", CuHeaders, locale, cancellationToken).ConfigureAwait(false) };
        foreach (var group in paid.GroupBy(s => s.AgentProfileId))
        {
            if (!byProfile.TryGetValue(group.Key, out var profile))
            {
                continue;
            }

            rows.Add(
            [
                year.ToString(CultureInfo.InvariantCulture),
                NameOf(profile, people),
                profile.TaxCode ?? string.Empty,
                profile.VatNumber ?? string.Empty,
                string.Equals(AgentFiscalRules.MandateOf(profile), EnasarcoMandates.SingleMandate, StringComparison.Ordinal) ? SingleMandateCausal : MultiMandateCausal,
                Sum(group, s => s.GrossCommission),
                Sum(group, s => s.WithholdingBase),
                Sum(group, s => s.WithholdingAmount),
                Sum(group, s => s.EnasarcoAgent),
                string.Join(' ', group.Select(s => s.Number)),
            ]);
        }

        return CsvDocument.ToBytes(rows);
    }

    /// <summary>Builds the Enasarco payment trace of a year or of one quarter.</summary>
    /// <param name="year">The year of the periods.</param>
    /// <param name="quarter">The quarter, or <see langword="null"/> for the whole year.</param>
    /// <param name="locale">The language of the headers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes of the CSV file.</returns>
    public async Task<byte[]> EnasarcoAsync(int year, int? quarter, LocaleCode? locale, CancellationToken cancellationToken)
    {
        var start = new DateOnly(year, 1, 1);
        var end = new DateOnly(year, 12, 31);
        var counted = new[] { StatementStatuses.Approved, StatementStatuses.Invoiced, StatementStatuses.Paid };
        var inYear = (await statements
                .ListAsync(s => counted.Contains(s.Status) && s.PeriodEnd >= start && s.PeriodEnd <= end, cancellationToken)
                .ConfigureAwait(false))
            .Where(s => quarter is null || QuarterOf(s.PeriodEnd) == quarter)
            .OrderBy(s => s.Id.ToString(), StringComparer.Ordinal)
            .ToList();
        var (people, byProfile) = await LoadAgentsAsync(inYear, cancellationToken).ConfigureAwait(false);
        var rows = new List<IReadOnlyList<string>> { await HeaderAsync("enasarco", EnasarcoHeaders, locale, cancellationToken).ConfigureAwait(false) };
        var grouped = inYear
            .GroupBy(s => s.AgentProfileId.ToString("D") + "|" + QuarterOf(s.PeriodEnd).ToString(CultureInfo.InvariantCulture), StringComparer.Ordinal)
            .OrderBy(g => g.Key, StringComparer.Ordinal);
        foreach (var group in grouped)
        {
            var parts = group.Key.Split('|');
            if (!byProfile.TryGetValue(Guid.Parse(parts[0]), out var profile) || !AgentFiscalRules.IsItalianRegime(profile))
            {
                continue;
            }

            rows.Add(
            [
                year.ToString(CultureInfo.InvariantCulture),
                parts[1],
                profile.EnasarcoRegistrationNumber ?? string.Empty,
                NameOf(profile, people),
                profile.TaxCode ?? string.Empty,
                AgentFiscalRules.MandateOf(profile),
                Sum(group, s => s.EnasarcoBase),
                Sum(group, s => s.EnasarcoAgent),
                Sum(group, s => s.EnasarcoCompany),
                Sum(group, s => s.FirrAccrual),
                string.Join(' ', group.Select(s => s.Number)),
            ]);
        }

        return CsvDocument.ToBytes(rows);
    }

    private static int QuarterOf(DateOnly day) => (int)Math.Ceiling(day.Month / 3d);

    private static string Sum(IEnumerable<Statement> group, Func<Statement, decimal> field) =>
        DecimalText.Format(CommissionMath.Round(group.Sum(field)), DecimalText.AmountScale);

    private static string NameOf(AgentProfile profile, IReadOnlyDictionary<Guid, SalesRepresentative> people) =>
        people.TryGetValue(profile.SalesRepresentativeId, out var representative) ? representative.Name : string.Empty;

    private async Task<(IReadOnlyDictionary<Guid, SalesRepresentative> People, IReadOnlyDictionary<Guid, AgentProfile> Profiles)> LoadAgentsAsync(
        IReadOnlyList<Statement> rows,
        CancellationToken cancellationToken)
    {
        var profileIds = rows.Select(s => s.AgentProfileId).Distinct().ToList();
        var found = profileIds.Count == 0 ? [] : await profiles.ListAsync(p => profileIds.Contains(p.Id), cancellationToken).ConfigureAwait(false);
        var representativeIds = found.Select(p => p.SalesRepresentativeId).Distinct().ToList();
        var people = representativeIds.Count == 0 ? [] : await representatives.ListAsync(r => representativeIds.Contains(r.Id), cancellationToken).ConfigureAwait(false);
        return (people.ToDictionary(r => r.Id), found.ToDictionary(p => p.Id));
    }

    private async Task<IReadOnlyList<string>> HeaderAsync(string group, (string Key, string Fallback)[] headers, LocaleCode? locale, CancellationToken cancellationToken)
    {
        var cells = new List<string>();
        foreach (var (key, fallback) in headers)
        {
            cells.Add(await translator.TranslateAsync($"agent_commissions.export.{group}.{key}", locale, parameters: null, cancellationToken).ConfigureAwait(false) ?? fallback);
        }

        return cells;
    }
}
