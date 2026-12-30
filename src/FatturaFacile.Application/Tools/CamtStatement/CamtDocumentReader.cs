// <copyright file="CamtDocumentReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Tools.CamtStatement;

/// <summary>
/// Reads one camt.052, camt.053 or camt.054 document by the local names of its elements. DTD processing is prohibited, no
/// external resource is resolved and the encoding is the one declared by the document.
/// </summary>
internal static class CamtDocumentReader
{
    private const string Credit = "CRDT";
    private const string Debit = "DBIT";

    private static readonly (string Message, string Item, string Kind)[] Messages =
    [
        ("BkToCstmrStmt", "Stmt", "camt.053"),
        ("BkToCstmrDbtCdtNtfctn", "Ntfctn", "camt.054"),
        ("BkToCstmrAcctRpt", "Rpt", "camt.052"),
    ];

    private static readonly string[] OpeningCodes = ["OPBD", "PRCD"];

    /// <summary>Reads a document.</summary>
    /// <param name="fileName">The name to show.</param>
    /// <param name="content">The bytes.</param>
    /// <returns>The statements.</returns>
    /// <exception cref="BusinessRuleViolationException">The document cannot be read.</exception>
    public static IReadOnlyList<CamtParsedStatement> Read(string fileName, ReadOnlyMemory<byte> content)
    {
        var root = Load(content).Root;
        if (root is null || !string.Equals(root.Name.LocalName, "Document", StringComparison.Ordinal))
        {
            throw CamtErrors.Unsupported();
        }

        List<CamtParsedStatement> statements = [];
        foreach (var (message, item, kind) in Messages)
        {
            statements.AddRange(CamtXml.Children(root, message, item).Select(element => Statement(fileName, kind, element)));
        }

        return statements.Count > 0 ? statements : throw CamtErrors.Unsupported();
    }

    /// <summary>Reads a document of an archive.</summary>
    /// <param name="fileName">The name to show.</param>
    /// <param name="content">The bytes.</param>
    /// <returns>The statements, or <see langword="null"/> when the document is not readable.</returns>
    public static IReadOnlyList<CamtParsedStatement>? TryRead(string fileName, ReadOnlyMemory<byte> content)
    {
        try
        {
            return Read(fileName, content);
        }
        catch (BusinessRuleViolationException exception) when (
            string.Equals(exception.Code, CamtErrors.UnreadableCode, StringComparison.Ordinal)
            || string.Equals(exception.Code, CamtErrors.UnsupportedCode, StringComparison.Ordinal))
        {
            return null;
        }
    }

    private static XDocument Load(ReadOnlyMemory<byte> content)
    {
        var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null, MaxCharactersInDocument = CamtLimits.MaxXmlBytes };
        using var stream = new MemoryStream(content.ToArray(), writable: false);
        using var reader = XmlReader.Create(stream, settings);
        try
        {
            return XDocument.Load(reader);
        }
        catch (XmlException)
        {
            throw CamtErrors.Unreadable();
        }
    }

    private static CamtParsedStatement Statement(string fileName, string kind, XElement element)
    {
        var account = Compact(CamtXml.Text(element, "Acct", "Id", "IBAN") ?? CamtXml.Text(element, "Acct", "Id", "Othr", "Id")) ?? string.Empty;
        var entries = CamtXml.Children(element, "Ntry");
        var currency = CamtXml.Text(element, "Acct", "Ccy")
            ?? CamtXml.First(element, "Bal", "Amt")?.Attribute("Ccy")?.Value
            ?? CamtXml.First(element, "Ntry", "Amt")?.Attribute("Ccy")?.Value
            ?? string.Empty;
        var header = new CamtStatementDto
        {
            FileName = fileName,
            Kind = kind,
            Id = Cut(CamtXml.Text(element, "Id")),
            Account = account,
            Currency = currency,
            Owner = Cut(CamtXml.Text(element, "Acct", "Ownr", "Nm")),
            Bank = Cut(CamtXml.Text(element, "Acct", "Svcr", "FinInstnId", "Nm")
                ?? CamtXml.Text(element, "Acct", "Svcr", "FinInstnId", "BICFI")
                ?? CamtXml.Text(element, "Acct", "Svcr", "FinInstnId", "BIC")),
            From = CamtXml.ParseDate(CamtXml.Text(element, "FrToDt", "FrDtTm")),
            To = CamtXml.ParseDate(CamtXml.Text(element, "FrToDt", "ToDtTm")),
            Opening = Balance(element, currency, OpeningCodes),
            Closing = Balance(element, currency, ["CLBD"]),
        };
        return new CamtParsedStatement(header, [.. entries.SelectMany(entry => Entry(account, currency, entry))]);
    }

    private static CamtBalanceDto? Balance(XElement statement, string currency, string[] codes)
    {
        var balance = CamtXml.Children(statement, "Bal")
            .FirstOrDefault(b => codes.Contains(CamtXml.Text(b, "Tp", "CdOrPrtry", "Cd"), StringComparer.Ordinal));
        if (balance is null)
        {
            return null;
        }

        var (amount, ccy) = Amount(CamtXml.First(balance, "Amt"), currency) ?? throw CamtErrors.Unreadable();
        return new CamtBalanceDto(Sign(CamtXml.Text(balance, "CdtDbtInd")) * amount, ccy, Date(balance, "Dt"));
    }

    private static IEnumerable<CamtMovementDto> Entry(string account, string statementCurrency, XElement element)
    {
        var (booked, currency) = Amount(CamtXml.First(element, "Amt"), statementCurrency) ?? throw CamtErrors.Unreadable();
        var direction = CamtXml.Text(element, "CdtDbtInd");
        var amount = Sign(direction) * booked;
        var indicator = CamtXml.Text(element, "RvslInd");
        var reversal = string.Equals(indicator, "true", StringComparison.Ordinal) || string.Equals(indicator, "1", StringComparison.Ordinal);
        var status = (CamtXml.Text(element, "Sts", "Cd") ?? CamtXml.Text(element, "Sts")) switch
        {
            "PDNG" => CamtMovementStatuses.Pending,
            "INFO" => CamtMovementStatuses.Info,
            _ => CamtMovementStatuses.Booked,
        };
        var details = CamtXml.Children(element, "NtryDtls", "TxDtls");
        var shared = new CamtMovementDto
        {
            BookingDate = Date(element, "BookgDt"),
            ValueDate = Date(element, "ValDt"),
            Currency = currency,
            Status = status,
            Reversal = reversal,
            BankReference = Cut(CamtXml.Text(element, "AcctSvcrRef")),
            Batch = Math.Max(details.Count, 1),
        };
        var information = Cut(CamtXml.Text(element, "AddtlNtryInf"), CamtLimits.MaxDescriptionLength);

        // The booked amount always wins: transactions replace the entry only when they add up to it in its currency.
        var split = details.Count > 1 ? Split(details, direction, currency) : null;
        return details.Count switch
        {
            1 => [Transaction(shared, account, details[0], direction, amount, information)],
            _ when split is not null && split.Sum() == amount =>
                details.Select((detail, i) => Transaction(shared, account, detail, direction, split[i], information)),
            _ => [shared with { Amount = amount, Description = information }],
        };
    }

    private static decimal[]? Split(List<XElement> details, string? entryDirection, string currency)
    {
        var amounts = new decimal[details.Count];
        for (var i = 0; i < details.Count; i++)
        {
            var (value, found) = DetailAmounts(details[i], currency).FirstOrDefault(a => string.Equals(a.Currency, currency, StringComparison.Ordinal));
            if (found is null)
            {
                return null;
            }

            amounts[i] = Sign(CamtXml.Text(details[i], "CdtDbtInd") ?? entryDirection) * value;
        }

        return amounts;
    }

    private static IEnumerable<(decimal Value, string Currency)> DetailAmounts(XElement detail, string currency)
    {
        XElement?[] candidates =
        [
            CamtXml.First(detail, "Amt"),
            CamtXml.First(detail, "AmtDtls", "TxAmt", "Amt"),
            CamtXml.First(detail, "AmtDtls", "InstdAmt", "Amt"),
        ];
        return candidates.Select(c => Amount(c, currency)).Where(a => a is not null).Select(a => a!.Value);
    }

    private static CamtMovementDto Transaction(
        CamtMovementDto shared, string account, XElement detail, string? entryDirection, decimal amount, string? entryInformation)
    {
        var credit = string.Equals(CamtXml.Text(detail, "CdtDbtInd") ?? entryDirection, Credit, StringComparison.Ordinal);

        // A reversal keeps the parties of the original payment, so the other party is on the opposite side.
        var side = credit != shared.Reversal ? "Dbtr" : "Cdtr";
        if (account.Length > 0 && string.Equals(Compact(CamtXml.Text(detail, "RltdPties", side + "Acct", "Id", "IBAN")), account, StringComparison.Ordinal))
        {
            side = string.Equals(side, "Dbtr", StringComparison.Ordinal) ? "Cdtr" : "Dbtr";
        }

        var lines = string.Join(' ', CamtXml.Children(detail, "RmtInf", "Ustrd").Select(e => e.Value.Trim()).Where(v => v.Length > 0));
        var extra = CamtXml.Text(detail, "AddtlTxInf");
        var description = string.Join(" · ", new[] { lines, string.Equals(extra, lines, StringComparison.Ordinal) ? null : extra }
            .Where(part => !string.IsNullOrEmpty(part)));
        var absolute = Math.Abs(amount);
        var (originalValue, originalCurrency) = DetailAmounts(detail, shared.Currency)
            .FirstOrDefault(a => !string.Equals(a.Currency, shared.Currency, StringComparison.Ordinal) || a.Value != absolute);

        return shared with
        {
            Amount = amount,
            Counterparty = Cut(Party(detail, side) ?? Party(detail, "Ultmt" + side)),
            CounterpartyIban = Cut(Compact(CamtXml.Text(detail, "RltdPties", side + "Acct", "Id", "IBAN"))),
            Description = description.Length > 0 ? Cut(description, CamtLimits.MaxDescriptionLength) : entryInformation,
            Reference = Cut(Compact(CamtXml.Text(detail, "RmtInf", "Strd", "CdtrRefInf", "Ref"))),
            BankReference = Cut(CamtXml.Text(detail, "Refs", "AcctSvcrRef")) ?? shared.BankReference,
            OriginalAmount = originalCurrency is null ? null : originalValue,
            OriginalCurrency = originalCurrency,
        };
    }

    private static string? Party(XElement detail, string side) =>
        CamtXml.Text(detail, "RltdPties", side, "Nm") ?? CamtXml.Text(detail, "RltdPties", side, "Pty", "Nm");

    private static (decimal Value, string Currency)? Amount(XElement? element, string fallbackCurrency)
    {
        // XML decimals only: a thousands separator or a decimal comma makes the document unreadable instead of a wrong amount.
        if (element is null)
        {
            return null;
        }

        const NumberStyles Style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite;
        return decimal.TryParse(element.Value, Style, CultureInfo.InvariantCulture, out var value) && value <= ToolAmounts.MaximumAmount
            ? (value, element.Attribute("Ccy")?.Value ?? fallbackCurrency)
            : throw CamtErrors.Unreadable();
    }

    private static decimal Sign(string? direction) => direction switch
    {
        Credit => 1m,
        Debit => -1m,
        _ => throw CamtErrors.Unreadable(),
    };

    private static DateOnly? Date(XElement parent, string name) =>
        CamtXml.ParseDate(CamtXml.Text(parent, name, "Dt") ?? CamtXml.Text(parent, name, "DtTm"));

    private static string? Compact(string? value) =>
        value is null ? null : string.Concat(value.Where(c => !char.IsWhiteSpace(c))).ToUpperInvariant();

    private static string? Cut(string? value, int length = CamtLimits.MaxNameLength) => CamtXml.Truncate(value, length);
}
