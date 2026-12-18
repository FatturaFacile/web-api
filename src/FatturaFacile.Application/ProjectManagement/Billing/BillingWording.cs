// <copyright file="BillingWording.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.ValueObjects;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// The wording of the invoices of the billing engine. An Italian contract is always worded in Italian (FatturaPA); a Swiss one
/// follows the language of the request (de-CH, fr-CH, it-CH, en). The words come from the translation tables; the English
/// text is the fallback.
/// </summary>
/// <param name="translator">The translator.</param>
public sealed class BillingWording(ITranslator translator)
{
    private const string ProgressPattern = "(progress :from% -> :to%)";

    /// <summary>Gets the description of the progress line of a certificate.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="sal">The certificate.</param>
    /// <param name="projectLabel">The project number and name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description.</returns>
    public Task<string> ProgressLineAsync(PrjBillingContract contract, PrjSalCertificate sal, string projectLabel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(sal);
        return TextAsync(BillingRules.IsItalian(contract), ProgressKey(contract, sal), ProgressFallback(contract, sal), SalValues(sal, projectLabel), cancellationToken);
    }

    /// <summary>Gets the description of the advance deduction line of a certificate.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="sal">The certificate.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The description.</returns>
    public Task<string> AdvanceLineAsync(PrjBillingContract contract, PrjSalCertificate sal, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(sal);
        var values = Values(("number", sal.SalNumber));
        return BillingRules.IsItalian(contract)
            ? TextAsync(BillingRules.IsItalian(contract), "advance_line_it", "Advance payment deduction (SAL no. :number)", values, cancellationToken)
            : TextAsync(BillingRules.IsItalian(contract), "advance_line_ch", "Deduction of advance payments (statement no. :number)", values, cancellationToken);
    }

    /// <summary>Gets the notes of the invoice of a certificate: the progress, the retention and, in Switzerland, the contract reference.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="sal">The certificate.</param>
    /// <param name="projectLabel">The project number and name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notes.</returns>
    public Task<string> SalNotesAsync(PrjBillingContract contract, PrjSalCertificate sal, string projectLabel, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contract);
        ArgumentNullException.ThrowIfNull(sal);
        return SalNotesCoreAsync(contract, sal, projectLabel, cancellationToken);
    }

    /// <summary>Gets the notes of a time and materials invoice.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="projectNumber">The project number.</param>
    /// <param name="date">The date billed up to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notes.</returns>
    public Task<string> TimeAndMaterialsNotesAsync(PrjBillingContract contract, string projectNumber, DateOnly date, CancellationToken cancellationToken) =>
        TextAsync(BillingRules.IsItalian(contract), "tm_notes", "Project :number: time and materials up to :date", Values(("number", projectNumber), ("date", date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))), cancellationToken);

    /// <summary>Gets the notes of a time and materials invoice of a project without contract; an invoice in euros is worded in Italian.</summary>
    /// <param name="currency">The currency of the invoice.</param>
    /// <param name="projectNumber">The project number.</param>
    /// <param name="date">The date billed up to.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notes.</returns>
    public Task<string> TimeAndMaterialsNotesAsync(string currency, string projectNumber, DateOnly date, CancellationToken cancellationToken) =>
        TextAsync(IsItalian(currency), "tm_notes", "Project :number: time and materials up to :date", Values(("number", projectNumber), ("date", date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))), cancellationToken);

    /// <summary>Gets the label of a person the name of whom is unknown, for a project without contract.</summary>
    /// <param name="currency">The currency of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The label.</returns>
    public Task<string> StaffAsync(string currency, CancellationToken cancellationToken) => TextAsync(IsItalian(currency), "staff", "staff", values: null, cancellationToken);

    /// <summary>Gets the label of a person the name of whom is unknown.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The label.</returns>
    public Task<string> StaffAsync(PrjBillingContract contract, CancellationToken cancellationToken) => TextAsync(BillingRules.IsItalian(contract), "staff", "staff", values: null, cancellationToken);

    /// <summary>Gets the mark of a line cut by the cap.</summary>
    /// <param name="contract">The contract.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The mark.</returns>
    public Task<string> CappedAsync(PrjBillingContract contract, CancellationToken cancellationToken) => TextAsync(BillingRules.IsItalian(contract), "capped", "limited by the cap", values: null, cancellationToken);

    private static bool IsItalian(string currency) =>
        string.Equals(BillingRules.DefaultJurisdiction(currency), PrjBillingVocabulary.JurisdictionItaly, StringComparison.Ordinal);

    private static string ProgressKey(PrjBillingContract contract, PrjSalCertificate sal)
    {
        return (BillingRules.IsItalian(contract), sal.IsFinal) switch
        {
            (true, _) => "sal_line_it",
            (false, true) => "sal_line_ch_final",
            _ => "sal_line_ch_partial",
        };
    }

    private static string ProgressFallback(PrjBillingContract contract, PrjSalCertificate sal)
    {
        return (BillingRules.IsItalian(contract), sal.IsFinal) switch
        {
            (true, _) => "SAL no. :number - :project " + ProgressPattern,
            (false, true) => "Final settlement (Schlussabrechnung) no. :number - :project " + ProgressPattern,
            _ => "Partial invoice (Akontorechnung / Teilrechnung) no. :number - :project " + ProgressPattern,
        };
    }

    private static (string Key, string Fallback) RetentionPhrase(PrjBillingContract contract)
    {
        return (BillingRules.IsItalian(contract), string.IsNullOrEmpty(contract.Cig)) switch
        {
            (false, _) => ("retention_note_ch", "Guarantee retention (Garantierueckbehalt) :percent%: :amount withheld from the payment."),
            (true, true) => ("retention_note_it", "Guarantee retention :percent%: :amount withheld, to be released as per contract."),
            _ => ("retention_note_it_public", "Guarantee retention :percent% (art. 11 par. 6, Italian Legislative Decree 36/2023): :amount withheld, released on approval of the certificate of regular execution."),
        };
    }

    private static Dictionary<string, object?> SalValues(PrjSalCertificate sal, string projectLabel) =>
        Values(("number", sal.SalNumber), ("project", projectLabel), ("from", Number(sal.PreviousCompletionPercent)), ("to", Number(sal.CumulativeCompletionPercent)));

    private static Dictionary<string, object?> Values(params (string Name, object Value)[] pairs) =>
        pairs.ToDictionary(p => p.Name, p => (object?)Convert.ToString(p.Value, CultureInfo.InvariantCulture), StringComparer.Ordinal);

    private static string Number(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture);

    private static string Fill(string template, IReadOnlyDictionary<string, object?>? values)
    {
        var text = template;
        foreach (var pair in values ?? new Dictionary<string, object?>(StringComparer.Ordinal))
        {
            text = text.Replace(":" + pair.Key, Convert.ToString(pair.Value, CultureInfo.InvariantCulture), StringComparison.Ordinal);
        }

        return text;
    }

    private async Task<string> SalNotesCoreAsync(PrjBillingContract contract, PrjSalCertificate sal, string projectLabel, CancellationToken cancellationToken)
    {
        var notes = new List<string> { await ProgressLineAsync(contract, sal, projectLabel, cancellationToken).ConfigureAwait(false) };
        if (sal.GuaranteeRetentionWithheld > 0m)
        {
            var (key, fallback) = RetentionPhrase(contract);
            var values = Values(("percent", Number(BillingRules.EffectiveRetentionPercent(contract))), ("amount", Number(sal.GuaranteeRetentionWithheld)));
            notes.Add(await TextAsync(BillingRules.IsItalian(contract), key, fallback, values, cancellationToken).ConfigureAwait(false));
        }

        if (!BillingRules.IsItalian(contract) && contract.ContractReference is { } reference)
        {
            notes.Add(await TextAsync(BillingRules.IsItalian(contract), "contract_reference_ch", "Contract :reference.", Values(("reference", reference)), cancellationToken).ConfigureAwait(false));
        }

        return string.Join(' ', notes);
    }

    private async Task<string> TextAsync(bool italian, string key, string fallback, IReadOnlyDictionary<string, object?>? values, CancellationToken cancellationToken)
    {
        var locale = italian ? LocaleCode.ItalianItaly : null;
        var text = await translator.TranslateAsync("prj.billing." + key, locale, values, cancellationToken).ConfigureAwait(false);
        return text ?? Fill(fallback, values);
    }
}
