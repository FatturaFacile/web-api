// <copyright file="SyncOpenBankingConsentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>
/// Handles <see cref="SyncOpenBankingConsentCommand"/> (Laravel "OpenBankingStatementSync"): the movements already stored are skipped, so
/// the call can be repeated.
/// </summary>
/// <param name="gateway">The provider.</param>
/// <param name="access">The consent access.</param>
/// <param name="runs">The pulls.</param>
/// <param name="storedLines">The stored statement lines.</param>
/// <param name="importer">The statement importer.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed partial class SyncOpenBankingConsentCommandHandler(
    IOpenBankingGateway gateway,
    OpenBankingAccess access,
    IRepository<OpenBankingSyncRun> runs,
    IRepository<BankStatementLine> storedLines,
    BankStatementImporter importer,
    ITenantCalendar calendar,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SyncOpenBankingConsentCommand, OpenBankingSyncRunDto>
{
    /// <summary>The source format of the statements stored by a pull.</summary>
    public const string SourceFormat = "open_banking";

    private const int LookbackDays = 14;

    [GeneratedRegex(@"(?<!\d)\d{27}(?!\d)|RF\d{2}[A-Z0-9]{1,21}", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex StructuredReference { get; }

    /// <inheritdoc/>
    public Task<OpenBankingSyncRunDto> Handle(SyncOpenBankingConsentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Sha256(string text) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

    private static ParsedBankLine Parse(OpenBankingTransactionDto row, string iban)
    {
        var text = $"{row.Reference} {row.Description}".Replace(" ", string.Empty, StringComparison.Ordinal).ToUpperInvariant();
        var match = StructuredReference.Match(text);
        return new ParsedBankLine(
            row.Amount < 0m ? BankingVocabulary.Debit : BankingVocabulary.Credit,
            row.BookedAt,
            row.BookedAt,
            Math.Abs(row.Amount),
            FeeAmount: 0m,
            row.Currency,
            row.Reference,
            match.Success ? match.Value : null,
            row.Description,
            row.CounterpartName,
            row.CounterpartIban is null ? null : IbanChecks.Normalize(row.CounterpartIban),
            row.ExternalId,
            Sha256($"{SourceFormat}|{iban}|{row.ExternalId}"));
    }

    private async Task<OpenBankingSyncRunDto> HandleCoreAsync(SyncOpenBankingConsentCommand command, CancellationToken cancellationToken)
    {
        var consent = await access.FindAsync(command.ConsentId, cancellationToken).ConfigureAwait(false);
        var token = access.TokenOf(consent);
        var to = command.To.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var from = command.From.Value ?? to.AddDays(-LookbackDays);
        var run = new OpenBankingSyncRun(consent.Id, consent.Driver, from, to, clock.UtcNow);
        await runs.AddAsync(run, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            await PullAsync(run, consent, token, command.AutoReconcile.Value ?? true, cancellationToken).ConfigureAwait(false);
        }
        catch (DomainException exception)
        {
            run.Fail(exception.Message, clock.UtcNow);
            await SaveRunAsync(run, cancellationToken).ConfigureAwait(false);
            throw;
        }

        await SaveRunAsync(run, cancellationToken).ConfigureAwait(false);
        return OpenBankingPresenter.Present(run);
    }

    private async Task PullAsync(OpenBankingSyncRun run, OpenBankingConsent consent, string token, bool autoReconcile, CancellationToken cancellationToken)
    {
        var balance = await gateway.AccountBalanceAsync(token, consent.Iban, cancellationToken).ConfigureAwait(false);
        var rows = await gateway.TransactionsAsync(token, consent.Iban, run.FromDate, run.ToDate, cancellationToken).ConfigureAwait(false);
        var parsed = rows.Select(r => Parse(r, consent.Iban)).ToList();
        var keys = parsed.ConvertAll(l => l.DedupeKey);
        var known = (await storedLines.ListAsync(l => keys.Contains(l.DedupeKey), cancellationToken).ConfigureAwait(false))
            .Select(l => l.DedupeKey)
            .ToHashSet(StringComparer.Ordinal);
        var fresh = parsed.Where(l => !known.Contains(l.DedupeKey)).ToList();
        if (fresh.Count == 0)
        {
            run.Complete(rows.Count, 0, bankStatementId: null, clock.UtcNow);
            return;
        }

        var net = fresh.Sum(l => string.Equals(l.Direction, BankingVocabulary.Credit, StringComparison.Ordinal) ? l.Amount : -l.Amount);
        var statement = new ParsedBankStatement(SourceFormat, consent.Iban, balance.Currency.ToUpperInvariant(), run.ToDate, balance.Balance - net, balance.Balance, fresh);
        var hash = Sha256(string.Join('|', fresh.Select(l => l.DedupeKey)));
        var imported = await importer.ImportParsedAsync(statement, hash, autoReconcile, cancellationToken).ConfigureAwait(false);
        run.Complete(rows.Count, fresh.Count - imported.Duplicates, imported.Statement.Id, clock.UtcNow);
    }

    private async Task SaveRunAsync(OpenBankingSyncRun run, CancellationToken cancellationToken)
    {
        runs.Update(run);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
