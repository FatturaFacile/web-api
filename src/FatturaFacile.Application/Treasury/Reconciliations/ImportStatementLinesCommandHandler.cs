// <copyright file="ImportStatementLinesCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Treasury.Reconciliations;

/// <summary>
/// Handles <see cref="ImportStatementLinesCommand"/> (Laravel "BankReconciliationService::importStatement"): the movements are stored under
/// the bank account, a negative amount being a debit and a positive one a credit, and the statement is identified by a fingerprint of the
/// account, the period and the movements, so the same statement is refused the second time (422, "duplicate_bank_statement").
/// </summary>
/// <param name="bankAccounts">The bank accounts.</param>
/// <param name="importer">The statement importer.</param>
/// <param name="calendar">The calendar of the active tenant.</param>
public sealed class ImportStatementLinesCommandHandler(IRepository<BankAccount> bankAccounts, BankStatementImporter importer, ITenantCalendar calendar)
    : IRequestHandler<ImportStatementLinesCommand, TreasuryStatementDto>
{
    /// <summary>The format of a statement whose format is not stated.</summary>
    public const string DefaultFormat = "CAMT_053";

    /// <inheritdoc/>
    public Task<TreasuryStatementDto> Handle(ImportStatementLinesCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Sha256(string text) => Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(text)));

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

    private static string Day(DateOnly date) => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static string Fingerprint(Guid accountId, DateOnly statementDate, IReadOnlyList<(StatementLineInput Input, DateOnly Booking, DateOnly Value)> lines)
    {
        var text = new StringBuilder().Append(accountId).Append('|').Append(Day(statementDate));
        foreach (var (input, booking, value) in lines)
        {
            _ = text.Append('|').Append(Day(booking)).Append(',').Append(Day(value)).Append(',').Append(Amount(input.Amount!.Value))
                .Append(',').Append(input.BankReference).Append(',').Append(input.CustomerReference)
                .Append(',').Append(input.CounterpartyIban is null ? null : IbanChecks.Normalize(input.CounterpartyIban)).Append(',').Append(input.RemittanceInformation);
        }

        return Sha256(text.ToString());
    }

    private static ParsedBankLine Parsed(StatementLineInput input, DateOnly booking, DateOnly value, string currency, string key)
    {
        var amount = Math.Round(input.Amount!.Value, 2, MidpointRounding.AwayFromZero);
        return new ParsedBankLine(
            amount > 0m ? BankingVocabulary.Credit : BankingVocabulary.Debit,
            booking,
            value,
            Math.Abs(amount),
            FeeAmount: 0m,
            currency,
            input.CustomerReference,
            QrReference: null,
            input.RemittanceInformation,
            input.CounterpartyName,
            input.CounterpartyIban is null ? null : IbanChecks.Normalize(input.CounterpartyIban),
            input.BankReference,
            key);
    }

    private async Task<TreasuryStatementDto> HandleCoreAsync(ImportStatementLinesCommand command, CancellationToken cancellationToken)
    {
        var account = await bankAccounts.GetByIdAsync(command.BankAccountId.Value!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.BankAccountNotFound();
        var date = command.StatementDate.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var dated = command.Lines.Value!.Select(l => (Input: l, Booking: l.BookingDate ?? date, Value: l.ValueDate ?? date)).ToList();
        var hash = Fingerprint(account.Id, date, dated);
        var lines = dated.Select((l, index) => Parsed(l.Input, l.Booking, l.Value, account.Currency, Sha256(hash + "#" + index.ToString(CultureInfo.InvariantCulture)))).ToList();
        var credits = lines.Where(l => string.Equals(l.Direction, BankingVocabulary.Credit, StringComparison.Ordinal)).Sum(l => l.Amount);
        var debits = lines.Sum(l => l.Amount) - credits;
        var opening = command.OpeningBalance.Value ?? account.CurrentBalance;
        var closing = command.ClosingBalance.Value ?? (opening + credits - debits);
        var parsed = new ParsedBankStatement(command.Format.Value ?? DefaultFormat, account.Iban, account.Currency, date, opening, closing, lines);
        var imported = await importer.ImportParsedAsync(parsed, hash, autoReconcile: false, cancellationToken).ConfigureAwait(false);
        var statement = imported.Statement;
        return new TreasuryStatementDto(
            statement.Id,
            statement.BankAccountId,
            statement.StatementDate,
            statement.SourceFormat,
            statement.OpeningBalance,
            statement.ClosingBalance,
            statement.TotalDebits,
            statement.TotalCredits,
            statement.TotalEntries,
            statement.Status,
            statement.CreatedAt);
    }
}
