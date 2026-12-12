// <copyright file="BankStatementImporter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Stores an uploaded bank statement (Laravel "BankStatementImporter"): the file is read, filed under the bank account whose IBAN
/// it carries, its movements are stored (the ones imported before are skipped as duplicates) and, when asked, reconciled
/// automatically. The same file cannot be imported twice. A file that is not a camt.053 or camt.054 statement is refused with a
/// 422 problem.
/// </summary>
/// <param name="statements">The statement repository.</param>
/// <param name="lines">The line repository.</param>
/// <param name="bankAccounts">The bank account resolver.</param>
/// <param name="reconciler">The reconciler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class BankStatementImporter(
    IRepository<BankStatement> statements,
    IRepository<BankStatementLine> lines,
    IBankLedgerAccountResolver bankAccounts,
    BankLineReconciler reconciler,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// The problem code of a file that was imported before.
    /// </summary>
    public const string DuplicateFileCode = "duplicate_bank_statement";

    /// <summary>
    /// The problem code of a file in a format that is not supported.
    /// </summary>
    public const string UnsupportedFormatCode = "unsupported_statement_format";

    /// <summary>
    /// Computes the hash that identifies the text of a statement file.
    /// </summary>
    /// <param name="content">The text of the file.</param>
    /// <returns>The SHA-256, in lower case hexadecimal.</returns>
    public static string HashOf(string content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(content)));
    }

    /// <summary>
    /// Imports a statement file.
    /// </summary>
    /// <param name="content">The text of the file.</param>
    /// <param name="autoReconcile">Whether the lines are reconciled right after the import.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome of the import.</returns>
    /// <exception cref="BusinessRuleViolationException">The file is not a camt statement, is a CBI file or was imported before.</exception>
    public Task<BankStatementImport> ImportAsync(string content, bool autoReconcile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(content);
        return ImportCoreAsync(content, autoReconcile, cancellationToken);
    }

    /// <summary>
    /// Imports a statement that was read already (a CSV read through a mapping), identified by the hash of its source.
    /// </summary>
    /// <param name="parsed">The statement.</param>
    /// <param name="hash">The SHA-256 of the source text.</param>
    /// <param name="autoReconcile">Whether the lines are reconciled right after the import.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome of the import.</returns>
    /// <exception cref="BusinessRuleViolationException">The same source was imported before.</exception>
    public Task<BankStatementImport> ImportParsedAsync(ParsedBankStatement parsed, string hash, bool autoReconcile, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(parsed);
        ArgumentNullException.ThrowIfNull(hash);
        return StoreAsync(parsed, hash, autoReconcile, cancellationToken);
    }

    private Task<BankStatementImport> ImportCoreAsync(string content, bool autoReconcile, CancellationToken cancellationToken) =>
        content.AsSpan().TrimStart().StartsWith("<", StringComparison.Ordinal)
            ? StoreAsync(CamtStatementReader.Parse(content), HashOf(content), autoReconcile, cancellationToken)
            : throw new BusinessRuleViolationException(UnsupportedFormatCode, "Only camt.053 and camt.054 statements can be imported; CBI statements are not supported yet.");

    private async Task<BankStatementImport> StoreAsync(ParsedBankStatement parsed, string hash, bool autoReconcile, CancellationToken cancellationToken)
    {
        if (await statements.AnyAsync(s => s.ContentHash == hash, cancellationToken).ConfigureAwait(false))
        {
            throw new BusinessRuleViolationException(DuplicateFileCode, "This statement file has already been imported.");
        }

        var account = await bankAccounts.FindByIbanAsync(parsed.AccountIban, cancellationToken).ConfigureAwait(false);
        var statement = new BankStatement(parsed.SourceFormat, parsed.AccountIban, parsed.StatementDate, parsed.Currency);
        statement.SetBalances(parsed.OpeningBalance, parsed.ClosingBalance);
        statement.SetSource(hash, account?.Id);
        await statements.AddAsync(statement, cancellationToken).ConfigureAwait(false);

        var number = 0;
        var duplicates = 0;
        var credits = 0m;
        var debits = 0m;
        foreach (var parsedLine in parsed.Lines)
        {
            if (await lines.AnyAsync(l => l.DedupeKey == parsedLine.DedupeKey, cancellationToken).ConfigureAwait(false))
            {
                duplicates++;
                continue;
            }

            number++;
            var line = new BankStatementLine(statement.Id, number, parsedLine.BookingDate, parsedLine.Direction, parsedLine.Amount, parsedLine.Currency, parsedLine.DedupeKey);
            line.SetValueDate(parsedLine.ValueDate);
            line.SetDetails(parsedLine.Reference, parsedLine.QrReference, parsedLine.Description, parsedLine.CounterpartName, parsedLine.CounterpartIban, parsedLine.EntryReference, parsedLine.FeeAmount);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            if (string.Equals(parsedLine.Direction, BankingVocabulary.Credit, StringComparison.Ordinal))
            {
                credits += parsedLine.Amount;
            }
            else
            {
                debits += parsedLine.Amount;
            }
        }

        statement.SetTotals(number, duplicates, credits, debits);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var reconciled = autoReconcile && number > 0
            ? await reconciler.ReconcileStatementAsync(statement.Id, cancellationToken).ConfigureAwait(false)
            : 0;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new BankStatementImport(statement, duplicates, reconciled);
    }
}
