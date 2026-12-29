// <copyright file="CamtSamples.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using FatturaFacile.Application.Tools.CamtStatement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Invented camt documents for the statement viewer.</summary>
internal static class CamtSamples
{
    /// <summary>The account of the statements.</summary>
    public const string Account = "CH9300762011623852957";

    /// <summary>A document with one statement.</summary>
    public static string Statement(string entries, string wrapper = "BkToCstmrStmt", string item = "Stmt") =>
        $"""
        <?xml version="1.0" encoding="UTF-8"?>
        <Document xmlns="urn:iso:std:iso:20022:tech:xsd:camt.053.001.08">
          <{wrapper}>
            <{item}>
              <Id>S-1</Id>
              <FrToDt><FrDtTm>2026-03-01T00:00:00</FrDtTm><ToDtTm>2026-03-31T23:59:59</ToDtTm></FrToDt>
              <Acct>
                <Id><IBAN>{Account}</IBAN></Id>
                <Ccy>CHF</Ccy>
                <Ownr><Nm>Test SA</Nm></Ownr>
                <Svcr><FinInstnId><BICFI>TESTCHZZ</BICFI></FinInstnId></Svcr>
              </Acct>
              <Bal><Tp><CdOrPrtry><Cd>OPBD</Cd></CdOrPrtry></Tp><Amt Ccy="CHF">100.00</Amt><CdtDbtInd>DBIT</CdtDbtInd><Dt><Dt>2026-03-01</Dt></Dt></Bal>
              <Bal><Tp><CdOrPrtry><Cd>CLBD</Cd></CdOrPrtry></Tp><Amt Ccy="CHF">50.00</Amt><CdtDbtInd>CRDT</CdtDbtInd><Dt><Dt>2026-03-31</Dt></Dt></Bal>
              {entries}
            </{item}>
          </{wrapper}>
        </Document>
        """;

    /// <summary>One booked entry.</summary>
    public static string Entry(string amount, string direction = "CRDT", string details = "", string status = "BOOK", string currency = "CHF", string date = "2026-03-02") =>
        $"""<Ntry><Amt Ccy="{currency}">{amount}</Amt><CdtDbtInd>{direction}</CdtDbtInd><Sts><Cd>{status}</Cd></Sts><BookgDt><Dt>{date}</Dt></BookgDt><AcctSvcrRef>E1</AcctSvcrRef><AddtlNtryInf>Entry text</AddtlNtryInf><NtryDtls>{details}</NtryDtls></Ntry>""";

    /// <summary>A chosen XML file.</summary>
    public static CamtFile File(string content, string name = "march.xml") => new(name, Encoding.UTF8.GetBytes(content));

    /// <summary>A chosen ZIP archive.</summary>
    public static CamtFile Zip(params (string Name, string Content)[] entries)
    {
        using var stream = new MemoryStream();
        using (var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true))
        {
            foreach (var (name, content) in entries)
            {
                using var writer = new StreamWriter(archive.CreateEntry(name).Open(), new UTF8Encoding(false));
                writer.Write(content);
            }
        }

        return new CamtFile("statements.zip", stream.ToArray());
    }
}
