// <copyright file="CsvStatementParserTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Banking.Statements;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.Application.Banking.Statements;

/// <summary>
/// The CSV statement parser: the delimiters, quoting, date and amount formats, the columns, the dedupe keys and the refusals.
/// </summary>
public sealed class CsvStatementParserTests
{
    private const string Iban = "CH9300762011623852957";

    private static readonly Dictionary<string, string> NamedColumns = new(StringComparer.Ordinal)
    {
        ["booking_date"] = "Date",
        ["amount"] = "Amount",
        ["description"] = "Text",
        ["entry_reference"] = "Ref",
    };

    [Fact]
    public void Parse_ReadsSignedAmounts_WithTheLocaleOfTheMapping()
    {
        var parsed = CsvStatementParser.Parse("Date;Amount;Text;Ref\r\n10/03/2026;\"1.234,50\";\"Pay \"\"X\"\"\";R1\r\n11/03/2026;-20,00;Fee;R2\r\n", Mapping(NamedColumns));

        Assert.Equal(("csv", Iban, "EUR", new DateOnly(2026, 3, 11)), (parsed.SourceFormat, parsed.AccountIban, parsed.Currency, parsed.StatementDate));
        Assert.Equal(2, parsed.Lines.Count);
        Assert.Equal((1234.50m, "Pay \"X\"", "R1"), (parsed.Lines[0].Amount, parsed.Lines[0].Description, parsed.Lines[0].EntryReference));
        Assert.Equal(20m, parsed.Lines[1].Amount);
        Assert.NotEqual(parsed.Lines[0].Direction, parsed.Lines[1].Direction);
        Assert.NotEqual(parsed.Lines[0].DedupeKey, parsed.Lines[1].DedupeKey);
    }

    [Fact]
    public void Parse_ReadsPositionalColumns_DebitCreditColumnsAndFees()
    {
        var columns = new Dictionary<string, string>(StringComparer.Ordinal) { ["booking_date"] = "1", ["value_date"] = "2", ["debit"] = "3", ["credit"] = "4", ["fee"] = "5", ["counterpart_iban"] = "6", ["qr_reference"] = "7", ["counterpart_name"] = "8", ["reference"] = "9" };
        var mapping = Mapping(columns) with { HasHeader = false, Delimiter = ",", DateFormat = "Y-m-d", DecimalSeparator = ".", ThousandsSeparator = null };

        var parsed = CsvStatementParser.Parse((char)0xFEFF + "2026-03-10,2026-03-12,,150.25,-1.50,ch93 0076 2011 6238 5295 7,RF18 5390 0754 7034,Acme,REF-1\n,,,,,,,,\n2026-03-11,,30.00,,,,,,\n", mapping);

        Assert.Equal(2, parsed.Lines.Count);
        Assert.Equal((150.25m, 1.5m, new DateOnly(2026, 3, 12)), (parsed.Lines[0].Amount, parsed.Lines[0].FeeAmount, parsed.Lines[0].ValueDate));
        Assert.Equal("Acme", parsed.Lines[0].CounterpartName);
        Assert.Equal(30m, parsed.Lines[1].Amount);
        Assert.Equal(new DateOnly(2026, 3, 11), parsed.Lines[1].ValueDate);
    }

    [Fact]
    public void Parse_GivesRepeatedLinesDistinctKeys()
    {
        var parsed = CsvStatementParser.Parse("Date;Amount\r\n10/03/2026;5,00\r\n10/03/2026;5,00\r\n", Mapping(new Dictionary<string, string>(StringComparer.Ordinal) { ["booking_date"] = "Date", ["amount"] = "Amount" }));

        Assert.Equal(2, parsed.Lines.Select(l => l.DedupeKey).Distinct(StringComparer.Ordinal).Count());
    }

    [Theory]
    [InlineData("   ", "csv_empty_file")]
    [InlineData("Date;Amount;Text;Ref\r\n", "csv_no_rows")]
    [InlineData("Other;Cols\r\n1;2\r\n", "csv_invalid_mapping")]
    [InlineData("Date;Amount;Text;Ref\r\nnot-a-date;1,00;x;R\r\n", "csv_invalid_row")]
    [InlineData("Date;Amount;Text;Ref\r\n31/02/2026;1,00;x;R\r\n", "csv_invalid_row")]
    [InlineData("Date;Amount;Text;Ref\r\n10/03/2026;abc;x;R\r\n", "csv_invalid_row")]
    public void Parse_RefusesAFileItCannotRead(string content, string code)
    {
        var failure = Assert.Throws<BusinessRuleViolationException>(() => CsvStatementParser.Parse(content, Mapping(NamedColumns)));

        Assert.Equal(code, failure.Code);
    }

    [Fact]
    public void Parse_RefusesAMappingWithoutAnAccountOrWithoutTheRequiredColumns()
    {
        var noAccount = Assert.Throws<BusinessRuleViolationException>(() => CsvStatementParser.Parse("a", Mapping(NamedColumns) with { AccountIban = string.Empty }));
        var noAmount = Assert.Throws<BusinessRuleViolationException>(() => CsvStatementParser.Parse("a;b\r\n1;2\r\n", Mapping(new Dictionary<string, string>(StringComparer.Ordinal) { ["booking_date"] = "a" })));
        var noDate = Assert.Throws<BusinessRuleViolationException>(() => CsvStatementParser.Parse("a;b\r\n1;2\r\n", Mapping(new Dictionary<string, string>(StringComparer.Ordinal) { ["amount"] = "b" })));

        Assert.Equal("csv_missing_account", noAccount.Code);
        Assert.Equal("csv_invalid_mapping", noAmount.Code);
        Assert.Equal("csv_invalid_mapping", noDate.Code);
    }

    [Fact]
    public void Compact_RemovesTheWhiteSpace_AndUppercases()
    {
        Assert.Equal("CH9300762011623852957", CsvStatementParser.Compact("ch93 0076 2011\t6238 5295 7"));
        Assert.Throws<ArgumentNullException>(() => CsvStatementParser.Compact(null!));
        Assert.Throws<ArgumentNullException>(() => CsvStatementParser.Parse(null!, Mapping(NamedColumns)));
        Assert.Throws<ArgumentNullException>(() => CsvStatementParser.Parse("a", null!));
    }

    private static CsvStatementMapping Mapping(Dictionary<string, string> columns) =>
        new(columns, Iban, "EUR", ";", true, "d/m/Y", ",", ".");
}
