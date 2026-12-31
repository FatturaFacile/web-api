// <copyright file="RevenueRecognizer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The monthly revenue recognition of the subscriptions (Laravel "RevenueRecognitionService::recognizeRevenue"): per month, one ledger
/// entry (Dr deferred revenue / Cr revenue) for the slices of issued documents, which are flagged in the same save, so a second run posts
/// nothing twice. A month the ledger refuses (a missing or locked period) is reported and does not hold back the others. Every month is
/// saved on its own.
/// </summary>
/// <param name="obligations">The performance obligations.</param>
/// <param name="slices">The revenue slices.</param>
/// <param name="entries">The recognition entries.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="poster">The ledger source poster.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RevenueRecognizer(
    IRepository<PerformanceObligation> obligations,
    IRepository<RevenueSchedule> slices,
    IRepository<RevenueRecognitionEntry> entries,
    IRepository<Invoice> invoices,
    LedgerSourcePoster poster,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork)
{
    private const int ErrorMaxLength = 500;

    /// <summary>Recognizes the slices due up to a day, one ledger entry per month; each month is saved.</summary>
    /// <param name="asOf">The last day recognized.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries written, the amount, the ledger entries and the months that failed.</returns>
    public async Task<RecognitionResultDto> RecognizeAsync(DateOnly asOf, CancellationToken cancellationToken)
    {
        var due = await slices.ListAsync(s => !s.IsRecognized && s.PeriodDate <= asOf, cancellationToken).ConfigureAwait(false);
        var obligationIds = due.Select(s => s.PerformanceObligationId).Distinct().ToArray();
        var found = (await obligations.ListAsync(o => obligationIds.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);
        var documentIds = found.Values.Select(o => o.SourceDocumentId).Distinct().ToArray();
        var documents = (await invoices.ListAsync(i => documentIds.Contains(i.Id) && i.Status == InvoiceStatuses.Posted, cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        var months = due.Select(s => s.PeriodDate).Distinct().Order().ToArray();
        var entriesCount = 0;
        var total = 0m;
        var journals = new List<Guid>();
        var done = new List<DateOnly>();
        var errors = new List<RecognitionErrorDto>();
        foreach (var month in months)
        {
            var monthly = due.Where(s => s.PeriodDate == month && found.TryGetValue(s.PerformanceObligationId, out var o) && documents.ContainsKey(o.SourceDocumentId)).OrderBy(s => s.Id).ToList();
            if (monthly.Count == 0)
            {
                continue;
            }

            try
            {
                var (monthEntries, monthAmount, monthJournalId) = await RecognizeMonthAsync(month, monthly, found, documents, cancellationToken).ConfigureAwait(false);
                _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
                entriesCount += monthEntries;
                total += monthAmount;
                done.Add(month);
                if (monthJournalId is { } journalId)
                {
                    journals.Add(journalId);
                }
            }
            catch (DomainException exception)
            {
                var message = (exception as RequestValidationException)?.Errors.Values.SelectMany(m => m).FirstOrDefault() ?? exception.Message;
                errors.Add(new RecognitionErrorDto(month, message.Length > ErrorMaxLength ? message[..ErrorMaxLength] : message));
            }
        }

        return new RecognitionResultDto(entriesCount, SubscriptionMoney.Round2(total), journals, done, errors);
    }

    private static string Hash(Guid obligationId, DateOnly month, decimal amount, Guid? journalId) =>
        Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"{obligationId}|{month:yyyy-MM-dd}|{amount:0.00}|{journalId}"))));

    private async Task<(int Entries, decimal Amount, Guid? JournalId)> RecognizeMonthAsync(
        DateOnly month,
        IReadOnlyList<RevenueSchedule> monthly,
        IReadOnlyDictionary<Guid, PerformanceObligation> found,
        IReadOnlyDictionary<Guid, Invoice> documents,
        CancellationToken cancellationToken)
    {
        var pairs = new Dictionary<(Guid Deferred, Guid Revenue), decimal>();
        var byObligation = new Dictionary<Guid, decimal>();
        foreach (var slice in monthly)
        {
            var obligation = found[slice.PerformanceObligationId];
            var key = (obligation.GlDeferredAccountId, obligation.GlRevenueAccountId);
            pairs[key] = pairs.GetValueOrDefault(key) + slice.ScheduledAmount;
            byObligation[obligation.Id] = byObligation.GetValueOrDefault(obligation.Id) + slice.ScheduledAmount;
        }

        var currency = documents[found[monthly[0].PerformanceObligationId].SourceDocumentId].Currency;
        var lines = new List<JournalPostingLine>();
        foreach (var ((deferred, revenue), amount) in pairs)
        {
            var value = SubscriptionMoney.Round2(Math.Abs(amount));
            if (value == 0m)
            {
                continue;
            }

            var positive = amount > 0m;
            lines.Add(new JournalPostingLine { AccountId = positive ? deferred : revenue, DebitAmount = value, Currency = currency, Description = positive ? "Deferred revenue recognized" : "Revenue reversed to deferred" });
            lines.Add(new JournalPostingLine { AccountId = positive ? revenue : deferred, CreditAmount = value, Currency = currency, Description = positive ? "Subscription revenue" : "Deferred revenue restored" });
        }

        Guid? journalId = null;
        if (lines.Count > 0)
        {
            var label = month.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            var posted = await poster.PostAsync(
                new SourcePosting(JournalTypes.SubscriptionRevenueSource, Guid.CreateVersion7(), month, $"Subscription revenue recognized for {label}", lines, $"Subscription revenue {label}", SourcePosting.NewEntryNumber("SUB-REV-" + month.ToString("yyyyMM", CultureInfo.InvariantCulture))),
                cancellationToken).ConfigureAwait(false);
            journalId = posted.Entry.Id;
        }

        var now = await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        foreach (var slice in monthly)
        {
            slice.Recognize(now, journalId);
            slices.Update(slice);
        }

        foreach (var (obligationId, amount) in byObligation)
        {
            found[obligationId].Recognize(amount);
            obligations.Update(found[obligationId]);
            var rounded = SubscriptionMoney.Round2(amount);
            await entries.AddAsync(new RevenueRecognitionEntry(obligationId, month, rounded, currency, journalId, Hash(obligationId, month, rounded, journalId)), cancellationToken).ConfigureAwait(false);
        }

        return (byObligation.Count, byObligation.Values.Sum(), journalId);
    }
}
