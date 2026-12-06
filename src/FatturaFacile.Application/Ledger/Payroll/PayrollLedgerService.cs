// <copyright file="PayrollLedgerService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Closing;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// Posts a closed payroll run, one entry per run (Laravel "PayrollLedgerService::retry"): the amounts come from the payload the run
/// left, a missing mapping or period refuses the posting with a clear reason and the run keeps waiting. A reopened run is reversed on its
/// own date or, when that period is closed, today. The caller keeps the reason of a refusal and does not run this in a transaction.
/// </summary>
/// <param name="settings">The payroll settings repository.</param>
/// <param name="accounts">The account repository.</param>
/// <param name="posting">The journal posting service.</param>
/// <param name="periods">The fiscal period resolver.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="actor">The acting user.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class PayrollLedgerService(
    IRepository<PayrollLedgerSetting> settings,
    IRepository<LedgerAccount> accounts,
    JournalPostingService posting,
    FiscalPeriodResolver periods,
    AccountingCurrency currency,
    ClosingActor actor,
    ITenantCalendar calendar)
{
    /// <summary>
    /// The prefix of the number of a payroll entry.
    /// </summary>
    public const string EntryPrefix = "PAYROLL-";

    private const string ReopenReason = "Payroll run reopened";
    private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
    private const int SuffixLength = 10;

    /// <summary>
    /// Posts a run that was waiting, or books the reversal of a reopened one.
    /// </summary>
    /// <param name="payroll">The posting of the run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The posting, updated.</returns>
    /// <exception cref="RequestValidationException">The posting is refused: unmapped account, currency, balance, status or fiscal period.</exception>
    public Task<PayrollLedgerPosting> RetryAsync(PayrollLedgerPosting payroll, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payroll);
        return string.Equals(payroll.Status, PayrollPostingStatuses.ReversalPending, StringComparison.Ordinal)
            ? ReverseAsync(payroll, cancellationToken)
            : PostAsync(payroll, cancellationToken);
    }

    private static string NewEntryNumber() => EntryPrefix + RandomNumberGenerator.GetString(Alphabet, SuffixLength);

    private async Task<PayrollLedgerPosting> PostAsync(PayrollLedgerPosting payroll, CancellationToken cancellationToken)
    {
        if (string.Equals(payroll.Status, PayrollPostingStatuses.Posted, StringComparison.Ordinal))
        {
            return payroll;
        }

        if (!string.Equals(payroll.Status, PayrollPostingStatuses.Pending, StringComparison.Ordinal))
        {
            throw PayrollPostingErrors.WrongStatus(payroll.Status);
        }

        var accounting = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        if (!string.Equals(payroll.Currency, accounting, StringComparison.Ordinal))
        {
            throw PayrollPostingErrors.ForeignCurrency(payroll.Currency, accounting);
        }

        var payload = PayrollPostingPayload.Parse(payroll.Payload);
        var lines = await LinesAsync(payroll, payload, cancellationToken).ConfigureAwait(false);
        var period = await periods.ForDateAsync(payroll.RunDate, cancellationToken).ConfigureAwait(false);
        var year = payload.Year ?? payroll.RunDate.Year;
        var month = payload.Month ?? payroll.RunDate.Month;
        var label = string.Create(CultureInfo.InvariantCulture, $"Payroll {year:0000}-{month:00}");
        var request = new JournalPostingRequest
        {
            FiscalPeriodId = period.Id,
            PostingDate = payroll.RunDate,
            DocumentDate = payroll.RunDate,
            EntryNumber = NewEntryNumber(),
            JournalType = JournalTypes.Standard,
            Description = label,
            SourceDocumentType = JournalTypes.PayrollRunSource,
            SourceDocumentId = payroll.PayrollRunId,
            DocumentNumber = label,
            Status = JournalStatuses.Posted,
            Lines = lines,
        };
        var entry = await posting.CreateAndPostAsync(request, actor.Id, cancellationToken).ConfigureAwait(false);
        payroll.MarkPosted(entry.Entry.Id);
        return payroll;
    }

    private async Task<PayrollLedgerPosting> ReverseAsync(PayrollLedgerPosting payroll, CancellationToken cancellationToken)
    {
        var date = payroll.RunDate;
        try
        {
            _ = await periods.ForDateAsync(date, cancellationToken).ConfigureAwait(false);
        }
        catch (RequestValidationException)
        {
            date = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
            _ = await periods.ForDateAsync(date, cancellationToken).ConfigureAwait(false);
        }

        _ = await posting.ReverseAsync(payroll.JournalEntryId ?? Guid.Empty, date, ReopenReason, actor.Id, cancellationToken).ConfigureAwait(false);
        payroll.MarkReversed();
        return payroll;
    }

    private async Task<IReadOnlyList<JournalPostingLine>> LinesAsync(PayrollLedgerPosting payroll, PayrollPostingPayload payload, CancellationToken cancellationToken)
    {
        var setting = (await settings.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var buckets = PayrollBucketBuilder.Build(setting, payload);
        List<JournalPostingLine> lines = [];
        foreach (var bucket in buckets)
        {
            if (!await accounts.AnyAsync(a => a.Id == bucket.AccountId, cancellationToken).ConfigureAwait(false))
            {
                throw PayrollPostingErrors.MissingAccount(bucket.Role);
            }

            var net = bucket.Debit - bucket.Credit;
            if (net == 0m)
            {
                continue;
            }

            lines.Add(new JournalPostingLine
            {
                AccountId = bucket.AccountId,
                DebitAmount = net > 0m ? net : 0m,
                CreditAmount = net < 0m ? -net : 0m,
                Currency = payroll.Currency,
                Description = "Payroll: " + bucket.Role,
            });
        }

        return lines;
    }
}
