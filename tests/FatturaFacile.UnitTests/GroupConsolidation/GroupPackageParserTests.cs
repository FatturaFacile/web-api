// <copyright file="GroupPackageParserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Text;
using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.GroupConsolidation;

/// <summary>Tests of the reading of reporting packages.</summary>
public sealed class GroupPackageParserTests
{
    /// <summary>Delimiters, notations and the balance column are understood.</summary>
    /// <param name="content">The CSV.</param>
    [Theory]
    [InlineData("Account Code;balance\n1000;1'234.50\n\n")]
    [InlineData("account_code,debit,credit,balance\n1000,0,0,\"1.234,50\"\n")]
    [InlineData("account-code\tdebit\n1000\t1,234.50\n")]
    public void Csv_ReadsAmounts(string content)
    {
        var package = Parse("p.csv", content);

        Assert.Equal("csv", package.Source);
        Assert.Equal(1234.5m, package.Rows[0].Debit);
        Assert.Equal("1000", package.Rows[0].AccountName);
    }

    /// <summary>A negative balance is a credit, and a Windows-1252 file is decoded.</summary>
    [Fact]
    public void Csv_DecodesAnsiText()
    {
        byte[] content = [.. "account_code;account_name;balance\n2000;Societ"u8, 0xE0, .. ";-5\n"u8];

        var row = GroupPackageParser.Parse("p.csv", content).Rows[0];

        Assert.Equal("Societ\u00E0", row.AccountName);
        Assert.Equal(5m, row.Credit);
    }

    /// <summary>A JSON array or an object with lines is accepted.</summary>
    /// <param name="content">The JSON.</param>
    [Theory]
    [InlineData(/*lang=json,strict*/ "[{\"Account_Code\":\"1000\",\"debit\":7,\"nature\":\"ASSET\",\"opening_balance\":\"2\"}]")]
    [InlineData(/*lang=json,strict*/ "{\"lines\":[{\"account_code\":\"1000\",\"debit\":\"7\",\"nature\":\"asset\",\"opening_balance\":2}]}")]
    public void Json_ReadsRows(string content)
    {
        var row = Assert.Single(Parse("p.json", content).Rows);

        Assert.Equal(7m, row.Debit);
        Assert.Equal("asset", row.Nature);
        Assert.Equal(2m, row.OpeningBalance);
    }

    /// <summary>A workbook is recognized by its content.</summary>
    [Fact]
    public void Xlsx_ReadsRows()
    {
        var package = GroupPackageParser.Parse("p.bin", Workbook());

        Assert.Equal("xlsx", package.Source);
        Assert.Equal("1000", package.Rows[0].AccountCode);
        Assert.Equal(3m, package.Rows[0].Debit);
    }

    /// <summary>Files that are not packages are refused with their code.</summary>
    /// <param name="content">The content.</param>
    /// <param name="code">The error code.</param>
    [Theory]
    [InlineData("account_code;debit\n", "package_empty")]
    [InlineData("code;debit\n1;2\n", "package_header_missing")]
    [InlineData("account_code;debit\n;2\n", "package_row_invalid")]
    [InlineData("account_code;debit\n1;x\n", "package_number_invalid")]
    [InlineData("account_code;debit\n1;999999999999999999\n", "package_number_invalid")]
    [InlineData(/*lang=json,strict*/ "{\"rows\":[]}", "package_json_invalid")]
    [InlineData("[1]", "package_row_invalid")]
    [InlineData(/*lang=json,strict*/ "[{\"account_code\":{}}]", "package_row_invalid")]
    [InlineData("[", "package_json_invalid")]
    [InlineData("PK\u0003\u0004broken", "package_unreadable")]
    public void Invalid_IsRefused(string content, string code)
    {
        var error = Assert.Throws<BusinessRuleViolationException>(() => Parse("p.txt", content));

        Assert.Equal(code, error.Code);
    }

    /// <summary>The number of rows is bounded.</summary>
    [Fact]
    public void TooManyRows_AreRefused()
    {
        var content = "account_code\n" + string.Join('\n', Enumerable.Repeat("1", GroupPackageParser.MaxRows + 1));

        var error = Assert.Throws<BusinessRuleViolationException>(() => Parse("p.csv", content));

        Assert.Equal("package_too_large", error.Code);
    }

    private static GroupPackageContent Parse(string name, string content) => GroupPackageParser.Parse(name, Encoding.UTF8.GetBytes(content));

    private static byte[] Workbook()
    {
        using var buffer = new MemoryStream();
        using (var archive = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true))
        {
            Add(archive, "xl/workbook.xml", "<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><sheets><sheet name=\"A\" sheetId=\"1\" r:id=\"r1\"/></sheets></workbook>");
            Add(archive, "xl/_rels/workbook.xml.rels", "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"r1\" Target=\"worksheets/sheet1.xml\"/></Relationships>");
            Add(archive, "xl/worksheets/sheet1.xml", "<worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"><sheetData><row r=\"1\"><c r=\"A1\" t=\"inlineStr\"><is><t>account_code</t></is></c><c r=\"B1\" t=\"inlineStr\"><is><t>debit</t></is></c></row><row r=\"2\"><c r=\"A2\"><v>1000</v></c><c r=\"B2\"><v>3</v></c></row></sheetData></worksheet>");
        }

        return buffer.ToArray();
    }

    private static void Add(ZipArchive archive, string name, string content)
    {
        using var writer = new StreamWriter(archive.CreateEntry(name).Open());
        writer.Write(content);
    }
}
