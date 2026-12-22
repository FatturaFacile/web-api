// <copyright file="IntrastatFileBuilderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Intrastat;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The files of the declarations.</summary>
public sealed class IntrastatFileBuilderTests
{
    private static readonly DateOnly Today = new(2026, 5, 1);

    /// <summary>The declarations are written by period, each with its lines, and the digest is the one of the content.</summary>
    [Fact]
    public void Build_WritesTheDeclarationsInOrder()
    {
        var march = Item(3, 2);
        var february = Item(2, 1);

        var file = IntrastatFileBuilder.Build([march, february], Request("entratel"), Today);

        var text = Encoding.UTF8.GetString(file.Content.Span);
        var records = text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("HDR;entratel;1;ab1;;;20260501;01;2", records[0]);
        Assert.Equal("DEC;INTRA-1;2026;M;2;1;0;0;12345678901;;0;0;1", records[1]);
        Assert.Equal("LIN;1;1;DE;123456789;100;;1;1;84713000" + new string(';', 23) + "0", records[2]);
        Assert.StartsWith("DEC;INTRA-1;2026;M;3;2;", records[3], StringComparison.Ordinal);
        Assert.Equal(Convert.ToHexStringLower(SHA256.HashData(file.Content.Span)), file.Sha256);
        Assert.Equal("AB1_20260501_01.txt", file.FileName);
    }

    /// <summary>The file of a customs office is named after the user code, the site and the sequence.</summary>
    [Fact]
    public void Build_NamesTheFileOfACustomsOffice()
    {
        var request = Request("customs") with
        {
            UserCode = new Optional<string?>("ab12"),
            SiteProgressive = new Optional<int?>(5),
            Sequence = new Optional<string?>("zz"),
            TransmissionDate = new Optional<DateOnly?>(new DateOnly(2026, 6, 7)),
        };

        var file = IntrastatFileBuilder.Build([Item(1, 1)], request, Today);

        Assert.Equal("AB12005_20260607_ZZ.txt", file.FileName);
        Assert.StartsWith("HDR;customs;1;ab1;ab12;005;20260607;zz;1", Encoding.UTF8.GetString(file.Content.Span), StringComparison.Ordinal);
    }

    /// <summary>Without a sender the file is named after the obligated party, and without one after the form.</summary>
    [Fact]
    public void Build_NamesTheFileWithoutASender()
    {
        var request = Request("entratel") with { SenderCode = default };
        var anonymous = Item(1, 1);
        anonymous.Declaration.ObligatedVatNumber = null;

        var named = IntrastatFileBuilder.Build([Item(1, 1)], request, Today);
        var unnamed = IntrastatFileBuilder.Build([anonymous], request, Today);
        var empty = IntrastatFileBuilder.Build([], request, Today);

        Assert.Equal("12345678901_20260501_01.txt", named.FileName);
        Assert.Equal("INTRA_20260501_01.txt", unnamed.FileName);
        Assert.Equal("INTRA_20260501_01.txt", empty.FileName);
        Assert.Equal("HDR;entratel;1;;;;20260501;01;0\r\n", Encoding.UTF8.GetString(empty.Content.Span));
    }

    /// <summary>A text cannot break the records.</summary>
    [Fact]
    public void Build_CleansTheTexts()
    {
        var item = Item(1, 1);
        item.Lines[0].InvoiceNumber = "A;B\r\nC";
        item.Lines[0].InvoiceDate = new DateOnly(2026, 2, 3);

        var file = IntrastatFileBuilder.Build([item], Request("entratel"), Today);

        var text = Encoding.UTF8.GetString(file.Content.Span);
        Assert.Contains(";A B  C;20260203;", text, StringComparison.Ordinal);
        Assert.Equal(3, text.Split("\r\n", StringSplitOptions.RemoveEmptyEntries).Length);
    }

    /// <summary>The same input gives the same file.</summary>
    [Fact]
    public void Build_IsDeterministic()
    {
        var first = IntrastatFileBuilder.Build([Item(1, 1)], Request("entratel"), Today);
        var second = IntrastatFileBuilder.Build([Item(1, 1)], Request("entratel"), Today);

        Assert.Equal(first.Sha256, second.Sha256);
    }

    /// <summary>The arguments are required.</summary>
    [Fact]
    public void Build_RequiresItsArguments()
    {
        Assert.Throws<ArgumentNullException>(() => IntrastatFileBuilder.Build(null!, Request("entratel"), Today));
        Assert.Throws<ArgumentNullException>(() => IntrastatFileBuilder.Build([], null!, Today));
    }

    private static IntrastatFileRequest Request(string channel) => new()
    {
        Channel = new Optional<string?>(channel),
        CustomsSectionCode = new Optional<string?>("1"),
        SenderCode = new Optional<string?>("ab1"),
    };

    private static IntrastatFileDeclaration Item(int period, int reference)
    {
        var declaration = new IntrastatDeclaration { Year = 2026, Period = period, ReferenceNumber = reference, ObligatedVatNumber = "12345678901" };
        var line = new IntrastatDeclarationLine
        {
            Section = IntrastatSections.Goods,
            LineNumber = 1,
            PartnerCountryCode = "DE",
            PartnerVatNumber = "123456789",
            AmountEur = 100,
            TransactionNatureA = "1",
            TransactionNatureB = "1",
            Cn8Code = "84713000",
        };
        return new IntrastatFileDeclaration(declaration, [line]);
    }
}
