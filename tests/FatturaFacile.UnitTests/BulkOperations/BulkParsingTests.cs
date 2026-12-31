// <copyright file="BulkParsingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.BulkOperations;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.UnitTests.BulkOperations;

/// <summary>File reading, value parsing, normalization and row checks of the bulk engine.</summary>
public sealed class BulkParsingTests
{
    private static readonly IReadOnlySet<string> All = BulkQualityCatalog.Normalizers.Keys.ToHashSet(StringComparer.Ordinal);

    /// <summary>Numbers accept both decimal separators and grouping.</summary>
    /// <param name="text">The text.</param>
    /// <param name="expected">The value.</param>
    [Theory]
    [InlineData("12,5", "12.5")]
    [InlineData("1'234.50", "1234.50")]
    [InlineData("1.234,50", "1234.50")]
    [InlineData("1,234.50", "1234.50")]
    [InlineData("1,234,567", "1234567")]
    [InlineData("1.234.567", "1234567")]
    [InlineData("abc", null)]
    public void Decimal_ReadsFormats(string text, string? expected) =>
        Assert.Equal(expected is null ? null : decimal.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), BulkValueParser.ParseNumber(text));

    /// <summary>Typed values are converted or rejected with a code.</summary>
    /// <param name="type">The type.</param>
    /// <param name="text">The text.</param>
    /// <param name="value">The stored value.</param>
    /// <param name="error">The code.</param>
    [Theory]
    [InlineData(BulkFieldType.Flag, "ja", "true", null)]
    [InlineData(BulkFieldType.Flag, "No", "false", null)]
    [InlineData(BulkFieldType.Flag, "maybe", null, "invalid_boolean")]
    [InlineData(BulkFieldType.Date, "31.03.2026", "2026-03-31", null)]
    [InlineData(BulkFieldType.Date, "46023", "2026-01-01", null)]
    [InlineData(BulkFieldType.Date, "soon", null, "invalid_date")]
    [InlineData(BulkFieldType.WholeNumber, "3.5", null, "invalid_number")]
    [InlineData(BulkFieldType.WholeNumber, "3", "3", null)]
    [InlineData(BulkFieldType.Email, "a@b.example", "a@b.example", null)]
    [InlineData(BulkFieldType.Email, "nobody", null, "invalid_email")]
    public void Parse_ByType(BulkFieldType type, string text, string? value, string? error)
    {
        var parsed = BulkValueParser.Parse(new BulkField("x", type), text);

        Assert.Equal(value, parsed.Value);
        Assert.Equal(error, parsed.Error);
    }

    /// <summary>Length, range and accepted values are enforced.</summary>
    [Fact]
    public void Parse_Limits()
    {
        Assert.Equal("too_long", BulkValueParser.Parse(new BulkField("x") { MaxLength = 2 }, "abc").Error);
        Assert.Equal("out_of_range", BulkValueParser.Parse(new BulkField("x", BulkFieldType.Number) { Max = 10 }, "11").Error);
        Assert.Equal("asset", BulkValueParser.Parse(new BulkField("x", BulkFieldType.Choice) { AcceptedValues = ["asset"] }, "ASSET").Value);
        Assert.Equal("invalid_enum", BulkValueParser.Parse(new BulkField("x", BulkFieldType.Choice) { AcceptedValues = ["asset"] }, "other").Error);
    }

    /// <summary>Identifiers are checked with their control digits.</summary>
    [Fact]
    public void Checksums()
    {
        Assert.True(BulkChecksums.Iban("CH93 0076 2011 6238 5295 7"));
        Assert.False(BulkChecksums.Iban("CH9400762011623852957"));
        Assert.False(BulkChecksums.Iban("x"));
        Assert.True(BulkChecksums.ItalianVat("00743110157"));
        Assert.False(BulkChecksums.ItalianVat("00743110158"));
        Assert.False(BulkChecksums.ItalianVat("1"));
        Assert.True(BulkChecksums.SwissUid("123456788"));
        Assert.False(BulkChecksums.SwissUid("123456789"));
        Assert.False(BulkChecksums.SwissUid("1"));
        Assert.True(BulkChecksums.ItalianFiscalCode("RSSMRA80A01H501U"));
        Assert.False(BulkChecksums.ItalianFiscalCode("RSSMRA80A01H501A"));
        Assert.False(BulkChecksums.ItalianFiscalCode("RSS"));
    }

    /// <summary>Each field type has its own cleanup.</summary>
    /// <param name="name">The field.</param>
    /// <param name="type">The type.</param>
    /// <param name="input">The input.</param>
    /// <param name="country">The country.</param>
    /// <param name="expected">The result.</param>
    [Theory]
    [InlineData("first_name", BulkFieldType.Text, "  ANNA   MARIA ", "IT", "Anna Maria")]
    [InlineData("country", BulkFieldType.Text, "ch", "IT", "CH")]
    [InlineData("email", BulkFieldType.Email, "A@B.Example", "IT", "a@b.example")]
    [InlineData("iban", BulkFieldType.Iban, "ch93 0076", "CH", "CH930076")]
    [InlineData("uid_number", BulkFieldType.Vat, "che123456788 mwst", "CH", "CHE-123.456.788 MWST")]
    [InlineData("vat_number", BulkFieldType.Vat, "00743110157", "IT", "IT00743110157")]
    [InlineData("fiscal_code", BulkFieldType.FiscalCode, "rss mra", "IT", "RSSMRA")]
    [InlineData("phone", BulkFieldType.Phone, "091 123 45 67", "CH", "+41911234567")]
    [InlineData("phone", BulkFieldType.Phone, "0041 91", "IT", "+4191")]
    [InlineData("phone", BulkFieldType.Phone, "+41 (91)", "IT", "+4191")]
    [InlineData("phone", BulkFieldType.Phone, "333 12", "IT", "+3933312")]
    [InlineData("phone", BulkFieldType.Phone, "n/a", "IT", "n/a")]
    [InlineData("postal_code", BulkFieldType.PostalCode, "118", "IT", "00118")]
    [InlineData("postal_code", BulkFieldType.PostalCode, "690", "CH", "0690")]
    [InlineData("postal_code", BulkFieldType.PostalCode, "SW1A", "GB", "SW1A")]
    [InlineData("name", BulkFieldType.Text, "   ", "IT", null)]
    public void Normalize(string name, BulkFieldType type, string input, string country, string? expected) =>
        Assert.Equal(expected, BulkNormalizer.Normalize(new BulkField(name, type), input, All, country));

    /// <summary>Rows collect errors, warnings, defaults and lookups.</summary>
    [Fact]
    public void RowProcessor_ChecksRows()
    {
        var customers = BulkEntityRegistry.Find("customers")!;
        string[] headers = ["company_name", "iban", "vat_number", "payment_term_code", "email"];
        var mapping = headers.ToDictionary(h => h, h => (string?)h, StringComparer.Ordinal);
        var term = Guid.NewGuid();
        var lookups = new Dictionary<string, IReadOnlyDictionary<string, Guid>>(StringComparer.Ordinal)
        {
            ["payment_terms"] = new Dictionary<string, Guid>(StringComparer.Ordinal) { ["NET30"] = term },
        };
        var processor = new BulkRowProcessor(customers, headers, mapping, normalizers: null, lookups);

        var good = processor.Process(2, ["Acme", "CH9300762011623852957", "IT00743110157", "net30", "a@b.example"]);
        var bad = processor.Process(3, [string.Empty, "CH00", "IT123", "none", "x"]);
        var bare = processor.Process(4, ["Acme"]);

        Assert.Equal("valid", good.Status);
        Assert.Equal(term.ToString("D"), good.Values["payment_term_id"]);
        Assert.Equal("IT", good.Effective()["country"]);
        Assert.Equal("error", bad.Status);
        Assert.Contains(bad.Issues, i => string.Equals(i.Code, "missing_identity", StringComparison.Ordinal));
        Assert.Contains(bad.Issues, i => string.Equals(i.Code, "orphan_reference", StringComparison.Ordinal));
        Assert.Contains(bad.Issues, i => string.Equals(i.Code, "invalid_iban", StringComparison.Ordinal));
        Assert.Contains(bad.Issues, i => string.Equals(i.Code, "invalid_email", StringComparison.Ordinal));
        Assert.Equal("warning", bare.Status);
        Assert.Contains(bare.Issues, i => string.Equals(i.Code, "missing_fiscal_identifier", StringComparison.Ordinal));
    }

    /// <summary>Outliers of prices and stock are warnings; required values are errors.</summary>
    [Fact]
    public void RowProcessor_Products()
    {
        var products = BulkEntityRegistry.Find("products")!;
        string[] headers = ["sku", "name", "cost_price", "sale_price", "min_stock"];
        var processor = new BulkRowProcessor(
            products,
            headers,
            headers.ToDictionary(h => h, h => (string?)h, StringComparer.Ordinal),
            ["trim"],
            new Dictionary<string, IReadOnlyDictionary<string, Guid>>(StringComparer.Ordinal));

        var outlier = processor.Process(2, ["A", "B", "10", "5", "2000000"]);
        var missing = processor.Process(3, [string.Empty, "B", string.Empty, string.Empty, string.Empty]);

        Assert.Contains(outlier.Issues, i => string.Equals(i.Code, "price_outlier", StringComparison.Ordinal));
        Assert.Contains(outlier.Issues, i => string.Equals(i.Code, "quantity_outlier", StringComparison.Ordinal));
        Assert.Contains(missing.Issues, i => string.Equals(i.Code, "required", StringComparison.Ordinal));
    }

    /// <summary>Delimiter and encoding are detected; comment and empty rows are skipped.</summary>
    [Fact]
    public void FileReader_Csv()
    {
        var content = Encoding.UTF8.GetBytes("#hint;x\r\nname;city\r\n\r\n\"a;b\";Zürich\r\n");
        var latin = Encoding.Latin1.GetBytes("name,city\nx,Zürich\n");

        var sheet = BulkFileReader.Read(content, "csv", BulkFileReader.DetectDelimiter(content, "UTF-8"), BulkFileReader.DetectEncoding(content));

        Assert.Equal(["name", "city"], sheet.Headers);
        Assert.Equal("a;b", Assert.Single(sheet.Rows).Cells[0]);
        Assert.Equal("Windows-1252", BulkFileReader.DetectEncoding(latin));
        Assert.Equal("Zürich", BulkFileReader.Read(latin, "csv", ",", "Windows-1252").Rows[0].Cells[1]);
        Assert.Equal("Zürich", BulkFileReader.Read(latin, "csv", ",", "ISO-8859-1").Rows[0].Cells[1]);
        Assert.Empty(BulkFileReader.Read([], "csv", ",", "UTF-8").Headers);
        Assert.Equal("xlsx", BulkFileReader.Extension("a.XLSX"));
        Assert.Null(BulkFileReader.Extension("a.pdf"));
    }

    /// <summary>Cells are quoted and formulas neutralized.</summary>
    [Fact]
    public void CsvWriter_Neutralizes()
    {
        var text = Encoding.UTF8.GetString(BulkCsvWriter.Write([["=1", "a\"b", null]], ";", bom: false));

        Assert.Equal("\"'=1\";\"a\"\"b\";\"\"\r\n", text);
    }

    /// <summary>A parent link may not close a loop.</summary>
    [Fact]
    public void Hierarchy_RefusesLoops()
    {
        var (a, b) = (Guid.NewGuid(), Guid.NewGuid());
        var parents = new Dictionary<Guid, Guid?> { [a] = null, [b] = a };

        BulkHierarchy.Ensure(b, a, parents);

        _ = Assert.Throws<BusinessRuleViolationException>(() => BulkHierarchy.Ensure(a, b, parents));
    }
}
