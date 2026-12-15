// <copyright file="SmartReconciliationEngine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Settings;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>
/// Deterministic, ordered matching of a statement line with the open invoices: the structured reference (100), the exact amount with a
/// counterparty named by tax id (95), IBAN (92) or name (85), and the invoice number in the remittance text with one typo forgiven.
/// </summary>
/// <param name="data">The repositories.</param>
public sealed class SmartReconciliationEngine(SmartRepositories data)
{
    /// <summary>The largest number of proposals of a line.</summary>
    public const int MaxProposals = 5;

    private const int MaxOpenDocuments = 5000;

    private const int MinNumberLength = 4;

    /// <summary>Gives the money of a line.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The movement.</returns>
    public static StatementMovement MovementOf(BankStatementLine line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new StatementMovement(line.Amount, line.FeeAmount, line.Currency, string.Equals(line.Direction, BankingVocabulary.Credit, StringComparison.Ordinal));
    }

    /// <summary>Proposes documents for a line, best first.</summary>
    /// <param name="line">The line.</param>
    /// <param name="settings">The tuning.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>At most <see cref="MaxProposals"/> candidates.</returns>
    public Task<IReadOnlyList<ProposalCandidate>> ProposeAsync(BankStatementLine line, SmartSettings settings, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(settings);
        return ProposeCoreAsync(line, settings, cancellationToken);
    }

    /// <summary>Gives the rate that converts one currency into another on a day, direct or inverse, null when unknown.</summary>
    /// <param name="from">The source currency.</param>
    /// <param name="to">The target currency.</param>
    /// <param name="date">The day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rate.</returns>
    public async Task<decimal?> RateAsync(string from, string to, DateOnly date, CancellationToken cancellationToken)
    {
        if (string.Equals(from, to, StringComparison.OrdinalIgnoreCase))
        {
            return 1m;
        }

        var known = await data.Rates.ListAsync(r => r.EffectiveDate <= date, cancellationToken).ConfigureAwait(false);
        var latest = known.Where(r => r.IsReferenceRate && Joins(r, from, to)).OrderByDescending(r => r.EffectiveDate).ThenBy(r => string.Equals(r.Source, from, StringComparison.Ordinal) ? 0 : 1).FirstOrDefault();
        var usable = latest is { Rate: > 0m } ? latest : null;
        var direct = usable is not null && string.Equals(usable.Source, from, StringComparison.Ordinal);
        var inverted = usable is null ? (decimal?)null : Math.Round(1m / usable.Rate, 10, MidpointRounding.AwayFromZero);
        return direct ? usable!.Rate : inverted;
    }

    private static bool Joins(ExchangeRate rate, string from, string to) =>
        (string.Equals(rate.Source, from, StringComparison.Ordinal) && string.Equals(rate.Target, to, StringComparison.Ordinal))
        || (string.Equals(rate.Source, to, StringComparison.Ordinal) && string.Equals(rate.Target, from, StringComparison.Ordinal));

    private static string NameOf(Contact contact) => contact.DisplayName;

    private static List<ProposalCandidate> ByAmountAndCounterparty(
        BankStatementLine line,
        List<OpenDocument> documents,
        Dictionary<Guid, AmountAssessment> assessed,
        Dictionary<Guid, Contact> contacts,
        SmartSettings settings)
    {
        var text = $"{line.Description} {line.Reference}";
        var iban = IbanChecks.Normalize(line.CounterpartIban);
        var name = string.IsNullOrWhiteSpace(line.CounterpartName) ? line.Description : line.CounterpartName;
        var found = new List<(OpenDocument Document, int Confidence, string Reason)>();
        foreach (var document in documents)
        {
            if (!string.Equals(assessed[document.Id].Kind, AssessmentKinds.Exact, StringComparison.Ordinal) || !contacts.TryGetValue(document.ContactId, out var contact))
            {
                continue;
            }

            if (MatchingText.Mentions(text, contact.VatNumber) || MatchingText.Mentions(text, contact.FiscalCode))
            {
                found.Add((document, 95, "tax_id"));
            }
            else if (iban.Length > 0 && string.Equals(IbanChecks.Normalize(contact.Iban), iban, StringComparison.Ordinal))
            {
                found.Add((document, 92, "iban"));
            }
            else if (MatchingText.NameMatches(name, NameOf(contact), settings.NameSimilarity))
            {
                found.Add((document, 85, "name"));
            }
        }

        var perContact = found.GroupBy(f => f.Document.ContactId).ToDictionary(g => g.Key, g => g.Count());
        return found.ConvertAll(f =>
        {
            var tied = perContact[f.Document.ContactId] > 1;
            string[] reasons = tied ? ["exact_amount", f.Reason, "ambiguous"] : ["exact_amount", f.Reason];
            return new ProposalCandidate(f.Document, MatchRules.AmountCounterparty, tied ? f.Confidence - 10 : f.Confidence, assessed[f.Document.Id], reasons);
        });
    }

    private static List<ProposalCandidate> ByInvoiceNumber(
        BankStatementLine line,
        List<OpenDocument> documents,
        Dictionary<Guid, AmountAssessment> assessed,
        Dictionary<Guid, Contact> contacts,
        SmartSettings settings)
    {
        var raw = $"{line.Description} {line.Reference}";
        var text = MatchingText.Compact(raw);
        var tokens = MatchingText.Tokens(raw);
        var candidates = new List<ProposalCandidate>();
        foreach (var document in documents)
        {
            var number = MatchingText.Compact(document.Number);
            if (text.Length == 0 || number.Length < MinNumberLength)
            {
                continue;
            }

            var exact = text.Contains(number, StringComparison.Ordinal);
            if (!exact && !MatchingText.OneTypo(number, tokens))
            {
                continue;
            }

            var assessment = assessed[document.Id];
            var confidence = exact ? 85 : 70;
            var reasons = new List<string> { exact ? "invoice_number" : "invoice_number_approximate" };
            if (string.Equals(assessment.Kind, AssessmentKinds.FeeTolerance, StringComparison.Ordinal))
            {
                confidence -= 5;
                reasons.Add("bank_fee_tolerance");
            }
            else if (string.Equals(assessment.Kind, AssessmentKinds.Fx, StringComparison.Ordinal))
            {
                confidence -= 5;
                reasons.Add("fx_difference");
            }
            else if (string.Equals(assessment.Kind, AssessmentKinds.Partial, StringComparison.Ordinal))
            {
                confidence -= 15;
                reasons.Add("partial_payment");
            }

            if (contacts.TryGetValue(document.ContactId, out var contact) && MatchingText.NameMatches(line.CounterpartName, NameOf(contact), settings.NameSimilarity))
            {
                confidence += 5;
                reasons.Add("name");
            }

            candidates.Add(new ProposalCandidate(document, MatchRules.FuzzyInvoice, Math.Min(confidence, 94), assessment, reasons));
        }

        return candidates;
    }

    private async Task<IReadOnlyList<ProposalCandidate>> ProposeCoreAsync(BankStatementLine line, SmartSettings settings, CancellationToken cancellationToken)
    {
        var movement = MovementOf(line);
        var documents = await OpenDocumentsAsync(movement.IsCredit, cancellationToken).ConfigureAwait(false);
        if (documents.Count == 0)
        {
            return [];
        }

        var contactIds = documents.Select(d => d.ContactId).Distinct().ToList();
        var contacts = (await data.Contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id);
        var assessed = new Dictionary<Guid, AmountAssessment>();
        foreach (var document in documents)
        {
            var rate = await RateAsync(movement.Currency, document.Currency, line.BookingDate, cancellationToken).ConfigureAwait(false);
            if (AmountAssessor.Assess(movement, document.Currency, document.Due, rate, settings) is { } assessment)
            {
                assessed[document.Id] = assessment;
            }
        }

        var assessable = documents.Where(d => assessed.ContainsKey(d.Id)).ToList();
        var structured = await ByStructuredReferenceAsync(line, movement.IsCredit, assessable, assessed, cancellationToken).ConfigureAwait(false);
        var ranked = structured
            .Concat(ByAmountAndCounterparty(line, assessable, assessed, contacts, settings))
            .Concat(ByInvoiceNumber(line, assessable, assessed, contacts, settings))
            .GroupBy(c => c.Document.Id)
            .Select(g => g.OrderByDescending(c => c.Confidence).ThenBy(c => MatchRules.Rank(c.Rule)).First())
            .Where(c => c.Confidence >= settings.MinConfidence)
            .OrderByDescending(c => c.Confidence)
            .ThenBy(c => MatchRules.Rank(c.Rule))
            .Take(MaxProposals);
        return [.. ranked];
    }

    private async Task<List<ProposalCandidate>> ByStructuredReferenceAsync(
        BankStatementLine line,
        bool credit,
        List<OpenDocument> documents,
        Dictionary<Guid, AmountAssessment> assessed,
        CancellationToken cancellationToken)
    {
        var reference = MatchingText.Compact(line.QrReference);
        HashSet<Guid> matched;
        if (credit)
        {
            matched = reference.Length == 0 ? [] : [.. documents.Where(d => string.Equals(MatchingText.Compact(d.QrReference), reference, StringComparison.Ordinal)).Select(d => d.Id)];
        }
        else
        {
            var keys = new[] { line.QrReference, line.Reference, line.EntryReference }
                .Where(k => !string.IsNullOrWhiteSpace(k))
                .SelectMany(k => new[] { k!.Trim(), MatchingText.Compact(k) })
                .Distinct(StringComparer.Ordinal)
                .ToList();
            var paid = keys.Count == 0
                ? []
                : await data.PaymentLines.ListAsync(
                    p => p.InvoiceId != null && (keys.Contains(p.StructuredCreditorRef!) || keys.Contains(p.EndToEndId)),
                    cancellationToken).ConfigureAwait(false);
            matched = [.. paid.Select(p => p.InvoiceId!.Value)];
        }

        var found = documents
            .Where(d => matched.Contains(d.Id))
            .Select(d => new ProposalCandidate(d, MatchRules.StructuredReference, assessed[d.Id].IsComplete ? 100 : 90, assessed[d.Id], ["structured_reference"]));
        return [.. found];
    }

    private async Task<List<OpenDocument>> OpenDocumentsAsync(bool customers, CancellationToken cancellationToken)
    {
        if (customers)
        {
            var invoices = await data.Invoices.ListAsync(
                i => i.PaymentStatus != InvoiceStatuses.Paid && i.InvoiceType != InvoiceTypes.Proforma && i.InvoiceType != InvoiceTypes.CreditNote,
                cancellationToken).ConfigureAwait(false);
            var receivables = invoices
                .Take(MaxOpenDocuments)
                .Select(i => new OpenDocument(i.Id, BankingVocabulary.InvoiceMatch, i.InvoiceNumber, i.Currency, i.OutstandingAmount, i.ContactId, i.QrReference))
                .Where(d => d.Due > 0m);
            return [.. receivables];
        }

        var passive = await data.PassiveInvoices.ListAsync(i => i.PaymentStatus != PassiveInvoiceStatuses.Paid, cancellationToken).ConfigureAwait(false);
        var payables = passive
            .Where(i => !i.IsCreditNote && !i.IsPaymentBlocked)
            .Take(MaxOpenDocuments)
            .Select(i => new OpenDocument(i.Id, BankingVocabulary.PassiveInvoiceMatch, i.InvoiceNumber, i.Currency, i.OpenAmount, i.SupplierId, QrReference: null))
            .Where(d => d.Due > 0m);
        return [.. payables];
    }
}
