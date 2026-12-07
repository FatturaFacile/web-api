// <copyright file="CamtStatementReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml.Linq;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// Reads an ISO 20022 camt.053 statement or camt.054 notification into a <see cref="ParsedBankStatement"/> (Laravel
/// "Camt053Parser" and "Camt054Parser"): the header (account, balances, date) and one movement per transaction detail of every
/// entry, credits and debits alike. Reversal entries and entries without an amount are skipped.
/// </summary>
public static class CamtStatementReader
{
    private const string DefaultCurrency = "EUR";
    private const string Debit = "DBIT";
    private const int EntryReferenceMaxLength = 100;
    private const int DescriptionMaxLength = 500;
    private const string NotProvided = "NOTPROVIDED";

    private static readonly string[] StatementElements = ["Stmt", "Ntfctn", "Rpt"];
    private static readonly string[] OpeningCodes = ["OPBD", "PRCD"];
    private static readonly string[] ClosingCodes = ["CLBD", "CLAV"];

    /// <summary>
    /// Reads a camt document.
    /// </summary>
    /// <param name="xml">The XML text.</param>
    /// <returns>The statement.</returns>
    /// <exception cref="BusinessRuleViolationException">The text is not a camt statement with an account and at least one entry
    /// (code invalid_camt_file).</exception>
    public static ParsedBankStatement Parse(string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        var document = CamtXml.Load(xml);
        var statement = document.Descendants().FirstOrDefault(static e => StatementElements.Contains(e.Name.LocalName, StringComparer.Ordinal))
            ?? throw CamtXml.Invalid();
        var iban = CamtXml.Text(statement, "Acct", "Id", "IBAN") ?? CamtXml.Text(statement, "Acct", "Id", "Othr", "Id")
            ?? throw CamtXml.Invalid();
        var entries = CamtXml.Children(statement, "Ntry");
        if (entries.Count == 0)
        {
            throw CamtXml.Invalid();
        }

        var format = document.Descendants().Any(static e => string.Equals(e.Name.LocalName, "BkToCstmrDbtCdtNtfctn", StringComparison.Ordinal))
            ? BankingVocabulary.Camt054
            : BankingVocabulary.Camt053;
        var currency = CamtXml.Text(statement, "Acct", "Ccy") ?? CamtXml.First(entries[0], "Amt")?.Attribute("Ccy")?.Value ?? DefaultCurrency;
        var (opening, closing, closingDate) = Balances(statement);
        var statementDate = closingDate
            ?? CamtXml.ParseDate(CamtXml.Text(statement, "FrToDt", "ToDtTm"))
            ?? CamtXml.ParseDate(CamtXml.Text(statement, "CreDtTm"))
            ?? entries.Select(BookingDate).FirstOrDefault(static d => d is not null)
            ?? throw CamtXml.Invalid();

        var lines = new List<ParsedBankLine>();
        foreach (var entry in entries.Where(IsUsable))
        {
            var details = CamtXml.Children(entry, "NtryDtls", "TxDtls");
            var split = details.Count > 1;
            for (var index = 0; index < Math.Max(details.Count, 1); index++)
            {
                var line = ToLine(iban, entry, details.Count == 0 ? null : details[index], split, index, statementDate, currency);
                if (line is not null)
                {
                    lines.Add(line);
                }
            }
        }

        return new ParsedBankStatement(format, string.Concat(iban.Where(static c => !char.IsWhiteSpace(c))).ToUpperInvariant(), currency.ToUpperInvariant(), statementDate, opening, closing, lines);
    }

    private static bool IsUsable(XElement entry) =>
        !string.Equals(CamtXml.Text(entry, "RvslInd"), "true", StringComparison.OrdinalIgnoreCase);

    private static DateOnly? BookingDate(XElement entry) =>
        CamtXml.ParseDate(CamtXml.Text(entry, "BookgDt", "Dt") ?? CamtXml.Text(entry, "BookgDt", "DtTm"));

    private static (decimal? Opening, decimal? Closing, DateOnly? ClosingDate) Balances(XElement statement)
    {
        decimal? opening = null;
        decimal? closing = null;
        DateOnly? closingDate = null;
        foreach (var balance in CamtXml.Children(statement, "Bal"))
        {
            var code = CamtXml.Text(balance, "Tp", "CdOrPrtry", "Cd");
            var amount = CamtXml.Cents(CamtXml.Number(CamtXml.First(balance, "Amt")));
            var signed = string.Equals(CamtXml.Text(balance, "CdtDbtInd"), Debit, StringComparison.Ordinal) ? -amount : amount;
            if (OpeningCodes.Contains(code, StringComparer.Ordinal))
            {
                opening ??= signed;
            }
            else if (ClosingCodes.Contains(code, StringComparer.Ordinal))
            {
                closing ??= signed;
                closingDate ??= CamtXml.ParseDate(CamtXml.Text(balance, "Dt", "Dt") ?? CamtXml.Text(balance, "Dt", "DtTm"));
            }
        }

        return (opening, closing, closingDate);
    }

    private static ParsedBankLine? ToLine(string iban, XElement entry, XElement? detail, bool split, int index, DateOnly statementDate, string statementCurrency)
    {
        var amountElement = detail is not null && split
            ? CamtXml.First(detail, "AmtDtls", "TxAmt", "Amt") ?? CamtXml.First(detail, "Amt") ?? CamtXml.First(entry, "Amt")
            : CamtXml.First(entry, "Amt");
        var amount = CamtXml.Cents(CamtXml.Number(amountElement));
        if (amount <= 0m)
        {
            return null;
        }

        var credit = !string.Equals(CamtXml.Text(entry, "CdtDbtInd"), Debit, StringComparison.Ordinal);
        var currency = amountElement?.Attribute("Ccy")?.Value ?? statementCurrency;
        var booking = BookingDate(entry) ?? statementDate;
        var value = CamtXml.ParseDate(CamtXml.Text(entry, "ValDt", "Dt") ?? CamtXml.Text(entry, "ValDt", "DtTm")) ?? booking;
        var endToEnd = CamtXml.Text(detail, "Refs", "EndToEndId");
        var reference = string.Equals(endToEnd, NotProvided, StringComparison.OrdinalIgnoreCase) ? null : endToEnd;
        var structured = CamtXml.Text(detail, "RmtInf", "Strd", "CdtrRefInf", "Ref");
        var description = detail is null
            ? CamtXml.Text(entry, "AddtlNtryInf")
            : string.Join(' ', CamtXml.Children(detail, "RmtInf", "Ustrd").Select(static e => e.Value.Trim())).Trim();
        var entryReference = CamtXml.Text(detail, "Refs", "AcctSvcrRef") ?? CamtXml.Text(entry, "AcctSvcrRef");
        var party = credit ? "Dbtr" : "Cdtr";
        var direction = credit ? BankingVocabulary.Credit : BankingVocabulary.Debit;
        var key = CamtXml.Hash(
            iban,
            entryReference,
            reference,
            structured,
            direction,
            amount.ToString("0.##", CultureInfo.InvariantCulture),
            currency,
            booking.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            description,
            index.ToString(CultureInfo.InvariantCulture));
        return new ParsedBankLine(
            direction,
            booking,
            value,
            amount,
            Fee(entry, detail, split),
            currency,
            reference,
            structured is null ? null : string.Concat(structured.Where(static c => !char.IsWhiteSpace(c))),
            string.IsNullOrEmpty(description) ? null : CamtXml.Truncate(description, DescriptionMaxLength),
            CamtXml.Text(detail, "RltdPties", party, "Nm") ?? CamtXml.Text(detail, "RltdPties", party, "Pty", "Nm"),
            CamtXml.Text(detail, "RltdPties", party + "Acct", "Id", "IBAN"),
            CamtXml.Truncate(entryReference, EntryReferenceMaxLength),
            key);
    }

    private static decimal Fee(XElement entry, XElement? detail, bool split)
    {
        var fromDetail = Charges(detail);
        return fromDetail > 0m || split ? fromDetail : Charges(entry);
    }

    private static decimal Charges(XElement? node)
    {
        if (node is null)
        {
            return 0m;
        }

        var total = CamtXml.First(node, "Chrgs", "TtlChrgsAndTaxAmt");
        return total is not null
            ? CamtXml.Cents(CamtXml.Number(total))
            : CamtXml.Cents(CamtXml.Children(node, "Chrgs", "Rcrd", "Amt").Sum(CamtXml.Number));
    }
}
